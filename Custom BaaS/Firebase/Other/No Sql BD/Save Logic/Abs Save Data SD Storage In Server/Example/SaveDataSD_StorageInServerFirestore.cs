using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine;

/// <summary>
/// Реализация отправки данных из хранилища сразу в БД(без группировки данных)
/// </summary>
public class SaveDataSD_StorageInServerFirestore : AbsSaveDataSD_StorageInServer
{
    [SerializeField]
    private FirestoreSetDataStorage _firestoreSetData;

    [SerializeField]
    private GetDataSO_KeyPathData _keyPathUserId;

    [SerializeField]
    private TemplatePath _templatePathData;
    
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

    public override bool IsInit => true;
    public override event Action OnInit;

    private void Awake()
    {
        OnInit?.Invoke();
    }

    public override GetServerRequestData<bool> SaveData(KeyDataNoSqlBD key, Dictionary<string, object> data)
    {
        CallbackRequestDataWrapperT<bool> wrapperCallbackData = new CallbackRequestDataWrapperT<bool>(0);

        OnStartPushSaveData?.Invoke();

        FirebaseUser user = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser;

        if (user == null)
        {
            string textError = "Ошибка авторизации пользователя";

            _isSaveData = new DataIsContinue(false, textError);
            OnCompletedSaveData?.Invoke();

            var exception = new Exception(textError);

            wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
            wrapperCallbackData.Data.GetData = false;

            wrapperCallbackData.Data.IsGetDataCompleted = true;
            wrapperCallbackData.Data.Invoke();


            return wrapperCallbackData.DataGet;
        }

        var keyInsertPath = new Dictionary<KeyPathData, string>();
        keyInsertPath.Add(_keyPathUserId.GetData(), user.UserId);

        string path = _templatePathData.GetData(keyInsertPath);

        Dictionary<string, object> pushData = new Dictionary<string, object>();
        pushData.Add(key.GetKey(), data);

        var callback = _firestoreSetData.SetDataStorage(path, pushData, SetOptions.MergeAll);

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

                Debug.Log("Данные на сервер были успешно отправлены");

                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                wrapperCallbackData.Data.GetData = true;

                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();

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

                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = false;

                        wrapperCallbackData.Data.IsGetDataCompleted = true;
                        wrapperCallbackData.Data.Invoke();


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
                            Debug.Log("Ошибка отправки данных на сервер" + callback.GetData.Exception);
                        }

                        OnCompletedSaveData?.Invoke();

                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = false;

                        wrapperCallbackData.Data.IsGetDataCompleted = true;
                        wrapperCallbackData.Data.Invoke();

                        return;
                    }
                }
                else
                {
                    _callBackServer = StatusCallBackServer.Error;
                    _isSaveData = new DataIsContinue(false,
                        "Ошибка при отправке данных на сервер, попробуйте ещё раз");
                    Debug.Log("Ошибка при отправке данных на сервер, попробуйте ещё раз");
                    OnCompletedSaveData?.Invoke();

                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                    wrapperCallbackData.Data.GetData = false;

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();

                }
            }
        }

        return wrapperCallbackData.DataGet;
    }

}
