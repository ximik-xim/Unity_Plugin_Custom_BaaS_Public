using System;
using Firebase.Extensions;
using UnityEngine;

/// <summary>
/// Нужен для проверки, SDK нормально инициализировалось и работает, или нет
/// </summary>
public class InitSdkFirebase : MonoBehaviour
{
    [SerializeField]
    private bool _isInitAwake;

    public Firebase.DependencyStatus DependencyStatus => _dependencyStatus;
    private Firebase.DependencyStatus _dependencyStatus;
    public event Action OnUpdateDependencyStatus;
    
    private void Awake()
    {
        if (_isInitAwake ==true)
        {
            InitSdk();
        }
   
    }
    
    public void InitSdk()
    {
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => 
        {
            _dependencyStatus = task.Result;
            OnUpdateDependencyStatus?.Invoke();
        });
    }

}
