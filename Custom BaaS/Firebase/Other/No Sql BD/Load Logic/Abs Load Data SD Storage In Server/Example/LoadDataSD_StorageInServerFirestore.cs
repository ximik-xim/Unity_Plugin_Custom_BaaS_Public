using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine;

/// <summary>
/// Реализация получения данных из БД сразу в хранилища(без группировки данных)
/// </summary>
public class LoadDataSD_StorageInServerFirestore : AbsLoadDataSD_StorageInServer
{
    [SerializeField]
    private FirestoreGetDocument _firestoreGetDocument;

    [SerializeField]
    private GetDataSO_KeyPathData _keyPathUserId;

    [SerializeField]
    private TemplatePath _templatePathData;
        
    public event Action OnStartLoadData;
    
    /// <summary>
    /// Результат попытки выгрузить данные с сервера
    /// CallBackServer - это итоговый результат, если он Error, то на IsLoadData смотреть даже нет смысла
    /// </summary>
    public override StatusCallBackServer CallBackServer => _callBackServer;
    private StatusCallBackServer _callBackServer;
    
    /// <summary>
    /// Удалось ли выгрузить данные с сервера
    /// Если True - значит что да
    /// Если False - значит значит нет
    /// </summary>
    public DataIsContinue IsLoadData => _isLoadData;
    private DataIsContinue _isLoadData;
    public override event Action<List<TaskInfo>>  OnUpdateCallback;
    
    /// <summary>
    /// Данные полученные с сервера
    /// (По идеи тут не нужен, но что бы реализовать абстракцию прийдется сохранять данные от успешных запросов) 
    /// </summary>
    private Dictionary<string, object> _dataGet = new Dictionary<string, object>();
    
    public override bool IsInit => true;
    public override event Action OnInit;

    private void Awake()
    {
        OnInit?.Invoke();
    }
    
    public override Dictionary<string, object> GetLastData(KeyDataNoSqlBD key)
    {
        if (_dataGet != null && _dataGet.ContainsKey(key.GetKey()) == true) 
        {
            return SD_CustomSaveDataMethod.ConvertDictionary(_dataGet[key.GetKey()]);
        }

        return null;
    }
    

    public override GetServerRequestData<Dictionary<string,object>> LoadData(KeyDataNoSqlBD key, TaskInfo taskInfo)
    {
        CallbackRequestDataWrapperT<Dictionary<string,object>> wrapperCallbackData = new CallbackRequestDataWrapperT<Dictionary<string,object>>(0);

        OnStartLoadData?.Invoke();

        FirebaseUser user = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser;

        if (user == null)
        {
            string textError = "Ошибка авторизации пользователя";

            _isLoadData = new DataIsContinue(false, textError);

            wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
            wrapperCallbackData.Data.GetData = null;

            wrapperCallbackData.Data.IsGetDataCompleted = true;
            wrapperCallbackData.Data.Invoke();

            //Список Task которые привели к вызову обновления данных(в данном случае всего 1 Task это вызвало)
            List<TaskInfo> callbackTaskInfo = new List<TaskInfo>();
            callbackTaskInfo.Add(taskInfo);
            OnUpdateCallback?.Invoke(callbackTaskInfo);

            return wrapperCallbackData.DataGet;
        }

        var keyInsertPath = new Dictionary<KeyPathData, string>();
        keyInsertPath.Add(_keyPathUserId.GetData(), user.UserId);

        string path = _templatePathData.GetData(keyInsertPath);

        var callback = _firestoreGetDocument.GetDocumentStorage(path);

        if (callback.IsGetDataCompleted == false)
        {
            callback.OnGetDataCompleted += OnGetDataCompleted;
        }
        else
        {
            GetDataCompleted();
        }

        void OnGetDataCompleted()
        {
            callback.OnGetDataCompleted -= OnGetDataCompleted;
            GetDataCompleted();
        }

        void GetDataCompleted()
        {
            if (callback.StatusServer == StatusCallBackServer.Ok)
            {
                _callBackServer = StatusCallBackServer.Ok;
                _isLoadData = new DataIsContinue(true);

                Debug.Log("Данные с сервера были успешно выгружены");

                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;

                if (callback.GetData.Result != null)
                {
                    var dictionaryData = callback.GetData.Result.ToDictionary();
                    _dataGet = dictionaryData;

                    if (dictionaryData != null && dictionaryData.ContainsKey(key.GetKey()) == true) 
                    {
                        wrapperCallbackData.Data.GetData = SD_CustomSaveDataMethod.ConvertDictionary(dictionaryData[key.GetKey()]);
                    }
                    else
                    {
                        wrapperCallbackData.Data.GetData = null;
                    }
                }
                else
                {
                    wrapperCallbackData.Data.GetData = null;
                }
                
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
                
                //Список Task которые привели к вызову обновления данных(в данном случае всего 1 Task это вызвало)
                List<TaskInfo> callbackTaskInfo = new List<TaskInfo>();
                callbackTaskInfo.Add(taskInfo);
                OnUpdateCallback?.Invoke(callbackTaskInfo);
                return;
            }
            else
            {
                if (callback.GetData != null)
                {
                    if (callback.GetData.IsCanceled == true)
                    {
                        _callBackServer = StatusCallBackServer.Error;
                        string textError = "Выгрузка данных с сервера была отменена";

                        _isLoadData = new DataIsContinue(false, textError);

                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = null;

                        wrapperCallbackData.Data.IsGetDataCompleted = true;
                        wrapperCallbackData.Data.Invoke();
                        
                        //Список Task которые привели к вызову обновления данных(в данном случае всего 1 Task это вызвало)
                        List<TaskInfo> callbackTaskInfo = new List<TaskInfo>();
                        callbackTaskInfo.Add(taskInfo);
                        OnUpdateCallback?.Invoke(callbackTaskInfo);
                        return;
                    }

                    if (callback.GetData.IsFaulted == true)
                    {
                        _callBackServer = StatusCallBackServer.Error;
                        var firebaseEx = callback.GetData.Exception.InnerException as FirebaseException;

                        if (firebaseEx != null)
                        {
                            _isLoadData = new DataIsContinue(false,
                                RussianTextErrorFirebaseException.GetRussianError(firebaseEx));
                        }
                        else
                        {
                            _isLoadData = new DataIsContinue(false, "Ошибка при выгрузки данных с сервера");
                            Debug.Log("Ошибка при выгрузки данных с сервера" + callback.GetData.Exception);
                        }

                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = null;

                        wrapperCallbackData.Data.IsGetDataCompleted = true;
                        wrapperCallbackData.Data.Invoke();
                        
                        //Список Task которые привели к вызову обновления данных(в данном случае всего 1 Task это вызвало)
                        List<TaskInfo> callbackTaskInfo = new List<TaskInfo>();
                        callbackTaskInfo.Add(taskInfo);
                        OnUpdateCallback?.Invoke(callbackTaskInfo);
                        return;
                    }
                }
                else
                {
                    _callBackServer = StatusCallBackServer.Error;
                    _isLoadData = new DataIsContinue(false,
                        "Ошибка при выгрузки данных с сервера, попробуйте ещё раз");
                    Debug.Log("Ошибка при выгрузки данных с сервера, попробуйте ещё раз");

                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                    wrapperCallbackData.Data.GetData = null;

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();
                    
                    //Список Task которые привели к вызову обновления данных(в данном случае всего 1 Task это вызвало)
                    List<TaskInfo> callbackTaskInfo = new List<TaskInfo>();
                    callbackTaskInfo.Add(taskInfo);
                    OnUpdateCallback?.Invoke(callbackTaskInfo);
                }
            }
        }

        return wrapperCallbackData.DataGet;
    }
}
