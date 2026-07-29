using System;
using AdvancedInputFieldPlugin;
using Firebase;
using UnityEngine;

/// <summary>
/// Нужен что бы проверить, все ли условия выполнены,
/// для того что бы начать авторизацию пользователя
/// (пр. заполнены ли все поля)
/// Если все условия выполнены, то пробует авторизовать пользователя
/// (и возращает результат попытки авторизовать пользователя ввиде UserIsLogin)
/// </summary>
public class ControllerLoginUser : MonoBehaviour
{
    [SerializeField]
    private LogicListTaskContinueDKO _listTaskContinueDko;

    [SerializeField]
    private DKOKeyAndTargetAction _dko;

    [SerializeField]
    private GetDKOPatch _patchLoginUser;
    private AbsControllerLoginUser _loginUser;
    
    [SerializeField]
    private AbsGetAndSetText _inputFieldLogin;
    
    [SerializeField]
    private AbsGetAndSetText _inputFieldPassword;

    public event Action OnStartLoginUser;

    /// <summary>
    /// Результат попытки создать пользователя
    /// </summary>
    public DataIsContinue UserIsLogin => _userIsLogin;
    private DataIsContinue _userIsLogin;
    public event Action OnCompletedLoginUser;
    
    private void Awake()
    {
        if (_patchLoginUser.Init == false)
        {
            _patchLoginUser.OnInit += OnInitPatchLoginUser;
        }
        
        CheckInit();
    }
    
    
    private void OnInitPatchLoginUser()
    {
        if (_patchLoginUser.Init == true)
        {
            _patchLoginUser.OnInit -= OnInitPatchLoginUser;
            CheckInit();
        }
    }
    

    
    private void CheckInit()
    {
        if (_patchLoginUser.Init == true)  
        {
            _loginUser = _patchLoginUser.GetDKO<DKODataInfoT<AbsControllerLoginUser>>().Data;
        }
    }
    
    public void StartLoginUser()
    {
        OnStartLoginUser?.Invoke();
        
        var callback = _listTaskContinueDko.StartAction(_dko);

        if (callback.IsGetDataCompleted == false)
        {
            callback.OnGetDataCompleted += OnGetDataCompleted;
            return;
        }
        
        StartLoginUserFireBase();
    }

    private void OnGetDataCompleted()
    {
        if (_listTaskContinueDko.LastCallback.IsGetDataCompleted == true) 
        {
            _listTaskContinueDko.LastCallback.OnGetDataCompleted -= OnGetDataCompleted;
            StartLoginUserFireBase();
        }
    }


    private void StartLoginUserFireBase()
    {
        var data = _listTaskContinueDko.LastCallback.GetData;

        if (data.IsContinue == true)
        {
            var callback = _loginUser.LoginUser(_inputFieldLogin.GetText(), _inputFieldPassword.GetText());

            if (callback.IsGetDataCompleted == false) 
            {
                callback.OnGetDataCompleted += OnCheckLoginUser;
            }
            else
            {
                CheckLoginUser();
            }

            void OnCheckLoginUser()
            {
                callback.OnGetDataCompleted -= OnCheckLoginUser;
                CheckLoginUser();
            }

            void CheckLoginUser()
            {
                _userIsLogin = callback.GetData;
                OnCompletedLoginUser?.Invoke();
            }
        }
        else
        {
            _userIsLogin = new DataIsContinue(false, data.TextError);
            OnCompletedLoginUser?.Invoke();
        }
    }
}
