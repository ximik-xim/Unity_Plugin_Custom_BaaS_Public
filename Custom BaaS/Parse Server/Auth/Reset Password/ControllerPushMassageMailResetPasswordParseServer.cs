using System;
using System.Collections.Generic;
using Parse.Infrastructure;
using UnityEngine;
using Random = UnityEngine.Random;

public class ControllerPushMassageMailResetPasswordParseServer : AbsControllerPushMassageMailResetPassword
{
    [SerializeField]
    private PushMassageMailResetPasswordParseServer _checkMailConfirmation;
    
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();

    public override GetServerRequestData<DataIsContinue> PushMassageMailResetPassword(string mail)
    {
        int id = GetUniqueId();

        CallbackRequestDataWrapperT<DataIsContinue> wrapperCallbackData =
            new CallbackRequestDataWrapperT<DataIsContinue>(id);

        var callback = _checkMailConfirmation.PushMassageMailResetPassword(mail);

        if (callback.IsGetDataCompleted == false)
        {
            callback.OnGetDataCompleted += OnCheckPushMailConfirmation;
        }
        else
        {
            CheckPushMassageMailResetPassword();
        }

        void OnCheckPushMailConfirmation()
        {
            callback.OnGetDataCompleted -= OnCheckPushMailConfirmation;
            CheckPushMassageMailResetPassword();
        }

        void CheckPushMassageMailResetPassword()
        {
            if (callback.StatusServer == StatusCallBackServer.Ok)
            {
                if (callback.GetData.IsCanceled == true)
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                    wrapperCallbackData.Data.GetData =
                        new DataIsContinue(false, "Отправка сообщения на сброс пароля была отменена.");

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();

                    return;
                }

                if (callback.GetData.IsFaulted == true)
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;

                    var firebaseEx = callback.GetData.Exception.InnerException as ParseFailureException;

                    if (firebaseEx != null)
                    {
                        wrapperCallbackData.Data.GetData = new DataIsContinue(false,
                            RussianTextErrorParseServer.GetRussianError(firebaseEx));
                    }
                    else
                    {
                        wrapperCallbackData.Data.GetData =
                            new DataIsContinue(false, "Ошибка отправки сообщения на сброс пароля");
                    }

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();

                    return;
                }

                if (callback.GetData.IsCompleted == true)
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                    wrapperCallbackData.Data.GetData = new DataIsContinue(true);

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();

                    Debug.Log("Письмо было успешно отправлено");
                }
            }
            else
            {
                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                wrapperCallbackData.Data.GetData =
                    new DataIsContinue(false, "FirebaseAuth не инициализировался");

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