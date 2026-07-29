using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Firebase.Auth;
using Firebase.Extensions;
using Parse;
using UnityEngine;
using Random = UnityEngine.Random;

public class LoginUserParseServerAuth : MonoBehaviour
{
    public Task<ParseUser> TaskCreateUser => _taskCreateUser;
    private Task<ParseUser> _taskCreateUser;
    public event Action OnCreateUser;
    
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();
    
    public GetServerRequestData<Task<ParseUser>> LoginUser(string email, string password)
    {
        int id = GetUniqueId();

        CallbackRequestDataWrapperT<Task<ParseUser>> _wrapperCallbackData = new CallbackRequestDataWrapperT<Task<ParseUser>>(id);

        ParseClient currentUser = ParseClient.Instance;

        var taskData = currentUser.LogInAsync(email, password);

        UniTask.Void(async () =>
        {
            try
            {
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
