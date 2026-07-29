using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Firebase.Extensions;
using Parse;
using UnityEngine;
using Random = UnityEngine.Random;

public class CreateUserParseServerAuth : MonoBehaviour
{
    public Task TaskCreateUser => _taskCreateUser;
    private Task _taskCreateUser;
    public event Action OnCreateUser;
    
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();
    
    public GetServerRequestData<Task> CreateUser(string email, string password)
    {
        int id = GetUniqueId();
        CallbackRequestDataWrapperT<Task> _wrapperCallbackData = new CallbackRequestDataWrapperT<Task>(id);
        
        ParseUser newUser = new ParseUser
        {
            Username = email, // Parse требует Username. Используем email как логин.
            Email = email,
            Password = password
        };

        var taskData = newUser.SignUpAsync();

        UniTask.Void(async () =>
        {
            try
            {
                // Ждем выполнения таска (в фоновом или основном потоке — неважно)
                await taskData;
            }
            catch (System.Exception ex)
            {

            }
            finally
            {
                await UniTask.SwitchToMainThread();

                // Этот блок выполнится в ЛЮБОМ случае (и при успехе, и при ошибке)
                _taskCreateUser = taskData;

                _wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                _wrapperCallbackData.Data.GetData = taskData;
                _wrapperCallbackData.Data.IsGetDataCompleted = true;
                _wrapperCallbackData.Data.Invoke();

                OnCreateUser?.Invoke();
            }
        });
        
        return _wrapperCallbackData.DataGet;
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
