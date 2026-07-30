using System;
using UnityEngine;

public class ControllerPushMassageMailResetPassword : MonoBehaviour
{
    [SerializeField]
    private GetDKOPatch _pathPushMassageMailResetPassword;
    private AbsControllerPushMassageMailResetPassword _pushMassageMailResetPassword;
    
    [SerializeField]
    private LogicListTaskContinueDKO _listTaskContinueDko;

    [SerializeField]
    private DKOKeyAndTargetAction _dko;
    
    public event Action OnStartPushMassageMailResetPassword;
    
    /// <summary>
    /// Результат попытки отправить письмо подтверждения
    /// </summary>
    public DataIsContinue UserIsPushMassageMailResetPassword => _userIsPushMassageMailResetPassword;
    private DataIsContinue _userIsPushMassageMailResetPassword;
    public event Action OnCompletedPushMassageMailResetPassword;

    [SerializeField]
    private AbsGetAndSetText _inputFieldMail;
    
    private void Awake()
    {
        if (_pathPushMassageMailResetPassword.Init == false)
        {
            _pathPushMassageMailResetPassword.OnInit += OnInitPatchPushMassageMailResetPassword;
        }
        
        CheckInit();
    }
    
    private void OnInitPatchPushMassageMailResetPassword()
    {
        if (_pathPushMassageMailResetPassword.Init == true)
        {
            _pathPushMassageMailResetPassword.OnInit -= OnInitPatchPushMassageMailResetPassword;
            CheckInit();
        }
    }
    
    private void CheckInit()
    {
        if (_pathPushMassageMailResetPassword.Init == true)  
        {
            _pushMassageMailResetPassword = _pathPushMassageMailResetPassword.GetDKO<DKODataInfoT<AbsControllerPushMassageMailResetPassword>>().Data;
        }
    }
    
    public void StartPushMailConfirmation()
    {
        OnStartPushMassageMailResetPassword?.Invoke();
        
        var callback = _listTaskContinueDko.StartAction(_dko);

        if (callback.IsGetDataCompleted == false)
        {
            callback.OnGetDataCompleted += OnGetDataCompleted;
            return;
        }
        
        PushMailConfirmation();
    }
    
    private void OnGetDataCompleted()
    {
        if (_listTaskContinueDko.LastCallback.IsGetDataCompleted == true) 
        {
            _listTaskContinueDko.LastCallback.OnGetDataCompleted -= OnGetDataCompleted;
            PushMailConfirmation();
        }
    }
    
    
    private void PushMailConfirmation()
    {
        var data = _listTaskContinueDko.LastCallback.GetData;

        if (data.IsContinue == true)
        {
            var callback = _pushMassageMailResetPassword.PushMassageMailResetPassword(_inputFieldMail.GetText());

            if (callback.IsGetDataCompleted == false)
            {
                callback.OnGetDataCompleted += OnCheckPushMassageMailResetPassword;
            }
            else
            {
                CheckPushMailConfirmation();
            }

            void OnCheckPushMassageMailResetPassword()
            {
                callback.OnGetDataCompleted -= OnCheckPushMassageMailResetPassword;
                CheckPushMailConfirmation();
            }

            void CheckPushMailConfirmation()
            {
                _userIsPushMassageMailResetPassword = callback.GetData;
                OnCompletedPushMassageMailResetPassword?.Invoke();
            }
        }
        else
        {
            _userIsPushMassageMailResetPassword = new DataIsContinue(false, data.TextError);
            OnCompletedPushMassageMailResetPassword?.Invoke();
        }
    }
}
