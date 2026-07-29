using System;
using System.Collections.Generic;
using Parse.Infrastructure;
using UnityEngine;
using Random = UnityEngine.Random;

public class ControllerCheckMailConfirmationParseServer: AbsControllerCheckMailConfirmation
{
    [SerializeField]
    private CheckMailConfirmationParseServer _checkMailConfirmation;
    
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();
    
    public override GetServerRequestData<DataIsContinue> CheckMailConfirmation()
    {
        int id = GetUniqueId();
       
        CallbackRequestDataWrapperT<DataIsContinue> wrapperCallbackData = new CallbackRequestDataWrapperT<DataIsContinue>(id);
        
        var callback = _checkMailConfirmation.CheckMailConfirmation();

        if (callback.IsGetDataCompleted == false) 
        {
            callback.OnGetDataCompleted += OnCheckPushMailConfirmation;
        }
        else
        {
            CheckPushMailConfirmation();
        }

        void OnCheckPushMailConfirmation()
        {
            callback.OnGetDataCompleted -= OnCheckPushMailConfirmation;
            CheckPushMailConfirmation();
        }

        void CheckPushMailConfirmation()
        {
            if (callback.StatusServer == StatusCallBackServer.Ok) 
            {
                if (callback.GetData.TaskCallback.IsCanceled == true)
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                    wrapperCallbackData.Data.GetData = new DataIsContinue(false, "Проверка подтверждения mail была отменена.");

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();
                    
                    return;
                }
            
                if (callback.GetData.TaskCallback.IsFaulted == true)
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;

                    var firebaseEx = callback.GetData.TaskCallback.Exception.InnerException as ParseFailureException;
    
                    if (firebaseEx != null)
                    {
                        wrapperCallbackData.Data.GetData = new DataIsContinue(false, RussianTextErrorParseServer.GetRussianError(firebaseEx));
                    }
                    else
                    {
                        wrapperCallbackData.Data.GetData = new DataIsContinue(false, "Ошибка проверка подтверждения mail");
                    }
                    
                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();
         
                    return;
                }
                
                if (callback.GetData.IsEmailVerified == true)
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                    wrapperCallbackData.Data.GetData = new DataIsContinue(true);

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();
                
                    Debug.Log("mail был подтвержден");
                }
                else
                {
                    
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                    wrapperCallbackData.Data.GetData = new DataIsContinue(false);

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();
                
                    Debug.Log("mail был НЕ подтвержден");
                }
            }
            else
            {
                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                wrapperCallbackData.Data.GetData = new DataIsContinue(false, "Ошибка данных пользователя, авторизуйтесь еще раз");

                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
            }
        }

        return wrapperCallbackData.DataGet;
    }
    
    
    private int GetUniqueId()
    {
        int id = 0;
        while (true)
        {
            id = Random.Range(0, Int32.MaxValue - 1);
            if (_idCallback.Contains(id) == false)
            {
                break;
            }
        }

        return id;
    }
}
