using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Отвечает за создание пользователя через Firebase Auth
/// </summary>
public class CreateUserFirebaseAuth : MonoBehaviour
{
    public Task<AuthResult> TaskCreateUser => _taskCreateUser;
    private Task<AuthResult> _taskCreateUser;
    public event Action OnCreateUser;
    
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();
    
    public GetServerRequestData<Task<AuthResult>> CreateUser(string email, string password)
    {
        int id = GetUniqueId();
        CallbackRequestDataWrapperT<Task<AuthResult>> _wrapperCallbackData = new CallbackRequestDataWrapperT<Task<AuthResult>>(id);
        
        var auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            _taskCreateUser = task;
            
            _wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
            _wrapperCallbackData.Data.GetData = task;

            _wrapperCallbackData.Data.IsGetDataCompleted = true;
            _wrapperCallbackData.Data.Invoke();
            
            OnCreateUser?.Invoke();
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
