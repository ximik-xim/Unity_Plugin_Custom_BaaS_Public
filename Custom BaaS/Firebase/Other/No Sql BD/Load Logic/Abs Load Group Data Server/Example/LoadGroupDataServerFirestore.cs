using System;
using System.Collections;
using System.Collections.Generic;
using Firebase;
using Firebase.Auth;
using UnityEngine;

/// <summary>
/// Реализация получение сгруппированных данных из разных мест в БД Firestore
/// </summary>
public class LoadGroupDataServerFirestore : AbsLoadGroupDataServer
{
    [SerializeField]
    private FirestoreGetDocument _firestoreGetDocument;

    [SerializeField]
    private GetDataSO_KeyPathData _keyPathUserId;

    [SerializeField]
    private TemplatePath _templatePathData;
    
    public event Action OnStartLoadData;
    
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
    public DataIsContinue IsLoadData => _isLoadData;
    private DataIsContinue _isLoadData;
    public event Action OnCompletedLoadData;

    [SerializeField]
    private bool _printLog = false;
    
    public override GetServerRequestData<Dictionary<string,object>> LoadGroupData()
    {
        CallbackRequestDataWrapperT<Dictionary<string,object>> wrapperCallbackData = new CallbackRequestDataWrapperT<Dictionary<string,object>>(0);

        OnStartLoadData?.Invoke();
        PrintLog("Получ. сгруппированных данных с сервера Firestore P 100");
        FirebaseUser user = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser;

        if (user == null)
        {
            PrintLog("Получ. сгруппированных данных с сервера Firestore P 110");
            string textError = "Ошибка авторизации пользователя";

            _isLoadData = new DataIsContinue(false, textError);
            OnCompletedLoadData?.Invoke();

            var exception = new Exception(textError);

            wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
            wrapperCallbackData.Data.GetData = null;

            wrapperCallbackData.Data.IsGetDataCompleted = true;
            wrapperCallbackData.Data.Invoke();


            return wrapperCallbackData.DataGet;
        }

        var keyInsertPath = new Dictionary<KeyPathData, string>();
        keyInsertPath.Add(_keyPathUserId.GetData(), user.UserId);

        string path = _templatePathData.GetData(keyInsertPath);

        PrintLog("Получение сгруппированных данных на сервер P 1000");
        var callback = _firestoreGetDocument.GetDocumentStorage(path);

        PrintLog("Получ. сгруппированных данных с сервера Firestore P 120");
        if (callback.IsGetDataCompleted == false)
        {
            PrintLog("Получ. сгруппированных данных с сервера Firestore P 130");
            callback.OnGetDataCompleted += OnGetDataCompleted;
        }
        else
        {
            PrintLog("Получ. сгруппированных данных с сервера Firestore P 140");
            GetDataCompleted();
        }

        void OnGetDataCompleted()
        {
            PrintLog("Получ. сгруппированных данных с сервера Firestore P 150");
            callback.OnGetDataCompleted -= OnGetDataCompleted;
            GetDataCompleted();
        }

        void GetDataCompleted()
        {
            PrintLog("Получ. сгруппированных данных с сервера Firestore P 160");
            if (callback.StatusServer == StatusCallBackServer.Ok)
            {
                PrintLog("Получ. сгруппированных данных с сервера Firestore P 170");
                _callBackServer = StatusCallBackServer.Ok;
                _isLoadData = new DataIsContinue(true);
                OnCompletedLoadData?.Invoke();

                PrintLog("Данные с сервера были успешно выгружены");

                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;

                if (callback.GetData.Result != null)
                {
                    wrapperCallbackData.Data.GetData = callback.GetData.Result.ToDictionary();
                }
                else
                {
                    wrapperCallbackData.Data.GetData = null;
                }
                
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();

                return;
            }
            else
            {
                PrintLog("Получ. сгруппированных данных с сервера Firestore P 180");
                if (callback.GetData != null)
                {
                    PrintLog("Получ. сгруппированных данных с сервера Firestore P 190");
                    if (callback.GetData.IsCanceled == true)
                    {
                        PrintLog("Получ. сгруппированных данных с сервера Firestore P 200");
                        _callBackServer = StatusCallBackServer.Error;
                        string textError = "Выгрузка данных с сервера была отменена";

                        _isLoadData = new DataIsContinue(false, textError);
                        OnCompletedLoadData?.Invoke();

                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = null;

                        wrapperCallbackData.Data.IsGetDataCompleted = true;
                        wrapperCallbackData.Data.Invoke();


                        return;
                    }

                    if (callback.GetData.IsFaulted == true)
                    {
                        PrintLog("Получ. сгруппированных данных с сервера Firestore P 210");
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
                            PrintLog("Ошибка при выгрузки данных с сервера" + callback.GetData.Exception);
                        }

                        OnCompletedLoadData?.Invoke();

                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = null;

                        wrapperCallbackData.Data.IsGetDataCompleted = true;
                        wrapperCallbackData.Data.Invoke();

                        return;
                    }
                }
                else
                {
                    PrintLog("Получ. сгруппированных данных с сервера Firestore P 220");
                    _callBackServer = StatusCallBackServer.Error;
                    _isLoadData = new DataIsContinue(false,
                        "Ошибка при выгрузки данных с сервера, попробуйте ещё раз");
                    PrintLog("Ошибка при выгрузки данных с сервера, попробуйте ещё раз");
                    OnCompletedLoadData?.Invoke();

                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                    wrapperCallbackData.Data.GetData = null;

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();

                }
            }
        }

        return wrapperCallbackData.DataGet;
    }
    
    private void PrintLog(string text)
    {
        if (_printLog == true) 
        {
            Debug.Log(text);   
        }
    }
}
