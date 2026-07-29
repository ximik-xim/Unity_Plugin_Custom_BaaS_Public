using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Реализация отправки сгруппированных данных из разных мест в БД Firestore
/// </summary>
public class SaveGroupDataServerFirestore : AbsSaveGroupDataServer
{
    [SerializeField]
    private FirestoreSetDataStorage _firestoreSetData;

    [SerializeField]
    private GetDataSO_KeyPathData _keyPathUserId;

    [SerializeField]
    private TemplatePath _templatePathPublicData;
    
    public event Action OnStartPushSaveData;
    
    /// <summary>
    /// Результат попытки сохранить данные на сервер
    /// CallBackServer - это итоговый результат, если он Error, то на IsSaveData смотреть даже нет смысла
    /// </summary>
    public StatusCallBackServer CallBackServer => _callBackServer;
    private StatusCallBackServer _callBackServer;
    
    /// <summary>
    /// Удалось ли сохранить данные на сервер
    /// Если True - значит что да
    /// Если False - значит значит нет
    /// </summary>
    public DataIsContinue IsSaveData => _isSaveData;
    private DataIsContinue _isSaveData;
    public event Action OnCompletedSaveData;
    
    [SerializeField]
    private bool _printLog = false;
    
    public override GetServerRequestData<Task> SaveGroupData(Dictionary<string, object> data)
    {
        OnStartPushSaveData?.Invoke();
        
        FirebaseUser user = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser;

        if (user == null)
        {
            CallbackRequestDataWrapperT<Task> wrapperCallbackData = new CallbackRequestDataWrapperT<Task>(0);
            
            string textError = "Ошибка авторизации пользователя";

            _isSaveData = new DataIsContinue(false, textError);
            OnCompletedSaveData?.Invoke();

            var exception = new Exception(textError);
            
            wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
            wrapperCallbackData.Data.GetData = null;

            wrapperCallbackData.Data.IsGetDataCompleted = true;
            wrapperCallbackData.Data.Invoke();

            
            return wrapperCallbackData.DataGet;
        }

        var keyInsertPath = new Dictionary<KeyPathData, string>();
        keyInsertPath.Add(_keyPathUserId.GetData(), user.UserId);

        string path = _templatePathPublicData.GetData(keyInsertPath);
        
        PrintLog("Отправка сгруппированных данных на сервер P 1000");
        var callback = _firestoreSetData.SetDataStorage(path, data, SetOptions.MergeAll);
        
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
                _isSaveData = new DataIsContinue(true);
                OnCompletedSaveData?.Invoke();

                PrintLog("Данные на сервер были успешно отправлены");
                return;

            }
            else
            {
                if (callback.GetData != null)
                {
                    if (callback.GetData.IsCanceled == true)
                    {
                        _callBackServer = StatusCallBackServer.Error;
                        string textError = "Отправка данных на сервер отменена";

                        _isSaveData = new DataIsContinue(false, textError);
                        OnCompletedSaveData?.Invoke();


                        return;
                    }

                    if (callback.GetData.IsFaulted == true)
                    {
                        _callBackServer = StatusCallBackServer.Error;
                        var firebaseEx = callback.GetData.Exception.InnerException as FirebaseException;

                        if (firebaseEx != null)
                        {
                            _isSaveData = new DataIsContinue(false,
                                RussianTextErrorFirebaseException.GetRussianError(firebaseEx));
                        }
                        else
                        {
                            _isSaveData = new DataIsContinue(false, "Ошибка отправки данных на сервер");
                            PrintLog("Ошибка отправки данных на сервер" + callback.GetData.Exception);
                        }
                        
                        OnCompletedSaveData?.Invoke();
                        return;
                    }
                }
                else
                {
                    _callBackServer = StatusCallBackServer.Error;
                    _isSaveData = new DataIsContinue(false, "Ошибка при отправке данных на сервер, попробуйте ещё раз");
                    PrintLog("Ошибка при отправке данных на сервер, попробуйте ещё раз");
                    OnCompletedSaveData?.Invoke();    
                }
            }
        }

        return callback;
    }
    
    private void PrintLog(string text)
    {
        if (_printLog == true) 
        {
            Debug.Log(text);   
        }
    }
}
