using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

public class CheckMailConfirmationFirebase : MonoBehaviour
{
    public CheckMailConfirmationServer TaskCheckMailConfirmation => _taskCheckMailConfirmation;
    private CheckMailConfirmationServer _taskCheckMailConfirmation;
    public event Action OnCheckMailConfirmation;
    

    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();
    
    public GetServerRequestData<CheckMailConfirmationServer> CheckMailConfirmation()
    {
        int id = GetUniqueId();
        
        CallbackRequestDataWrapperT<CheckMailConfirmationServer> wrapperCallbackData = new CallbackRequestDataWrapperT<CheckMailConfirmationServer>(id);
            
        var user = Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser;

        if (user != null)
        {
            // Перезагружаем профиль пользователя, чтобы получить актуальный статус с сервера
            user.ReloadAsync().ContinueWithOnMainThread(task =>
            {

                _taskCheckMailConfirmation = new CheckMailConfirmationServer(task, user.IsEmailVerified);
               
                //это статус попытки проверки(даже если тут ок, по факту это значит что попытка была, но вот результат уже в Task)
                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                wrapperCallbackData.Data.GetData = _taskCheckMailConfirmation;

                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
            
                OnCheckMailConfirmation?.Invoke();
            });
        }
        else
        {
            _taskCheckMailConfirmation = null;
            
            wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
            wrapperCallbackData.Data.GetData = null;

            wrapperCallbackData.Data.IsGetDataCompleted = true;
            wrapperCallbackData.Data.Invoke();
            
            OnCheckMailConfirmation?.Invoke();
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
