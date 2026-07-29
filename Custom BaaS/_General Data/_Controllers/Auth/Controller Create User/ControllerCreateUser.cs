using System;
using AdvancedInputFieldPlugin;
using Firebase;
using UnityEngine;

/// <summary>
/// Нужен что бы проверить, все ли условия выполнены,
/// для того что бы начать создание пользователя
/// (пр. проверить совп. ли пароль в полях)
/// Если все условия выполнены, то пробует создать пользователя
/// (и возращает результат попытки создания пользователя ввиде UserIsCreate)
/// </summary>
public class ControllerCreateUser : MonoBehaviour
{
    [SerializeField]
    private LogicListTaskContinueDKO _listTaskContinueDko;

    [SerializeField]
    private DKOKeyAndTargetAction _dko;

    [SerializeField]
    private GetDKOPatch _patchCreateUser;
    private AbsControllerCreateUser _createUser;
    
    [SerializeField]
    private AbsGetAndSetText _inputFieldLogin;
    
    [SerializeField]
    private AbsGetAndSetText _inputFieldPassword;

    public event Action OnStartCreateUser;

    /// <summary>
    /// Результат попытки создать пользователя
    /// </summary>
    public DataIsContinue UserIsCreate => _userIsCreate;
    private DataIsContinue _userIsCreate;
    public event Action OnCompletedCreateUser;


    private void Awake()
    {
        if (_patchCreateUser.Init == false)
        {
            _patchCreateUser.OnInit += OnInitPatchCreateUser;
        }
        
        CheckInit();
    }
    
    
    private void OnInitPatchCreateUser()
    {
        if (_patchCreateUser.Init == true)
        {
            _patchCreateUser.OnInit -= OnInitPatchCreateUser;
            CheckInit();
        }
    }
    

    
    private void CheckInit()
    {
        if (_patchCreateUser.Init == true)  
        {
            _createUser = _patchCreateUser.GetDKO<DKODataInfoT<AbsControllerCreateUser>>().Data;
        }
    }

    public void StartCreateUser()
    {
        OnStartCreateUser?.Invoke();
        
        var callback = _listTaskContinueDko.StartAction(_dko);

        if (callback.IsGetDataCompleted == false)
        {
            callback.OnGetDataCompleted += OnGetDataCompleted;
            return;
        }
        
        StartCreateUserFireBase();
    }

    private void OnGetDataCompleted()
    {
        if (_listTaskContinueDko.LastCallback.IsGetDataCompleted == true) 
        {
            _listTaskContinueDko.LastCallback.OnGetDataCompleted -= OnGetDataCompleted;
            StartCreateUserFireBase();
        }
    }


    private void StartCreateUserFireBase()
    {
        var data = _listTaskContinueDko.LastCallback.GetData;

        if (data.IsContinue == true)
        {
            var callback = _createUser.CreateUser(_inputFieldLogin.GetText(), _inputFieldPassword.GetText());

            if (callback.IsGetDataCompleted == false) 
            {
                callback.OnGetDataCompleted += OnCheckLoginUser;
            }
            else
            {
                CheckCreateUser();
            }

            void OnCheckLoginUser()
            {
                callback.OnGetDataCompleted -= OnCheckLoginUser;
                CheckCreateUser();
            }

            void CheckCreateUser()
            {
                _userIsCreate = callback.GetData;
                OnCompletedCreateUser?.Invoke();
            }
        }
        else
        {
            _userIsCreate = new DataIsContinue(false, data.TextError);
            OnCompletedCreateUser?.Invoke();
        }
    }
}

