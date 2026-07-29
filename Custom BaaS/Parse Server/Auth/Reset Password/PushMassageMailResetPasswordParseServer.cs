using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Parse;
using UnityEngine;
using Random = UnityEngine.Random;

public class PushMassageMailResetPasswordParseServer : MonoBehaviour
{
    public Task PushMassageMailResetPasswordData => _pushMassageMailResetPassword;
    private Task _pushMassageMailResetPassword;
    public event Action OnPushMassageMailResetPassword;

    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();
    
    public GetServerRequestData<Task> PushMassageMailResetPassword(string mail)
    {
        int id = GetUniqueId();
        
        CallbackRequestDataWrapperT<Task> wrapperCallbackData = new CallbackRequestDataWrapperT<Task>(id);

        var user = ParseClient.Instance;

        if (user != null)
        {
            var taskData = user.RequestPasswordResetAsync(mail);
            
            UniTask.Void(async () =>
            {
                try
                {
                    await taskData;
                }
                catch (Exception ex)
                {
                    
                }
                finally
                {
                    // Возвращаемся в главный поток Unity для работы с вашими классами данных и ивентами
                    await UniTask.SwitchToMainThread();

                    _pushMassageMailResetPassword = taskData;
                
                    //это статус попытки отправки(даже если тут ок, по факту это значит что попытка была, но вот результат уже в Task)
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                    wrapperCallbackData.Data.GetData = taskData;

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();
            
                    OnPushMassageMailResetPassword?.Invoke();
                }
            });
        }
        else
        {
            _pushMassageMailResetPassword = null;
            
            wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
            wrapperCallbackData.Data.GetData = null;

            wrapperCallbackData.Data.IsGetDataCompleted = true;
            wrapperCallbackData.Data.Invoke();
            
            OnPushMassageMailResetPassword?.Invoke();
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
