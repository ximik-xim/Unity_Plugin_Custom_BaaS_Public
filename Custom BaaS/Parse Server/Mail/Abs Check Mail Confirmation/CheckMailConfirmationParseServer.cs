using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Parse;
using UnityEngine;
using Random = UnityEngine.Random;

public class CheckMailConfirmationParseServer : MonoBehaviour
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
            
        var user = ParseClient.Instance.GetCurrentUser();

        if (user != null)
        {
            // Стучимся на сервер и скачиваем обновленный профиль (аналог ReloadAsync)
            var taskData = user.FetchAsync();
            
            UniTask.Void(async () =>
            {
                bool isEmailVerified = false;
                
                try
                {
                    await taskData;
                   
                    // Достаем встроенное поле emailVerified (оно возвращает bool)
                    // В зависимости от версии SDK это может быть свойство currentUser.EmailVerified 
                    // или через Get<bool>("emailVerified")
                    isEmailVerified = user.Get<bool>("emailVerified");
                }
                catch (Exception ex)
                {
                }
                finally
                {
                    // Возвращаемся в главный поток Unity для работы с вашими классами данных и ивентами
                    await UniTask.SwitchToMainThread();

                    _taskCheckMailConfirmation = new CheckMailConfirmationServer(taskData, isEmailVerified);
               
                    //это статус попытки проверки(даже если тут ок, по факту это значит что попытка была, но вот результат уже в Task)
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                    wrapperCallbackData.Data.GetData = _taskCheckMailConfirmation;

                    wrapperCallbackData.Data.IsGetDataCompleted = true;
                    wrapperCallbackData.Data.Invoke();
            
                    OnCheckMailConfirmation?.Invoke();
                }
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
