using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Логика отправки письма подтверждения на почту в Firebase 
/// </summary>
public class PushMailConfirmationFirebase : MonoBehaviour
{
    public Task TaskPushMailConfirmation => _taskPushMailConfirmation;
    private Task _taskPushMailConfirmation;
    public event Action OnPushMailConfirmation;
    
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();

    public GetServerRequestData<Task> PushMailConfirmation()
    {
        int id = GetUniqueId();
        
        CallbackRequestDataWrapperT<Task> wrapperCallbackData = new CallbackRequestDataWrapperT<Task>(id);
            
        var user = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser;

        if (user != null)
        {
            user.SendEmailVerificationAsync().ContinueWithOnMainThread(task => {

                _taskPushMailConfirmation = task;
            
                //это статус попытки отправки(даже если тут ок, по факту это значит что попытка была, но вот результат уже в Task)
                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                wrapperCallbackData.Data.GetData = task;

                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
            
                OnPushMailConfirmation?.Invoke();
            });
        }
        else
        {
            _taskPushMailConfirmation = null;
            
            wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
            wrapperCallbackData.Data.GetData = null;

            wrapperCallbackData.Data.IsGetDataCompleted = true;
            wrapperCallbackData.Data.Invoke();
            
            OnPushMailConfirmation?.Invoke();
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
