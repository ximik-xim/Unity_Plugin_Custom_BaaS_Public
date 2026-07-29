using System;
using Firebase;
using UnityEngine;

public class ControllerPushMailConfirmation : MonoBehaviour
{
    [SerializeField]
    private GetDKOPatch _pathPushMailConfirmation;
    private AbsControllerPushMailConfirmation _pushMailConfirmation;
    
    public event Action OnStartPushMailConfirmation;
    
    /// <summary>
    /// Результат попытки отправить письмо подтверждения
    /// </summary>
    public DataIsContinue UserIsPushMailConfirmation => _userIsPushMailConfirmation;
    private DataIsContinue _userIsPushMailConfirmation;
    public event Action OnCompletedPushMailConfirmation;
    
    private void Awake()
    {
        if (_pathPushMailConfirmation.Init == false)
        {
            _pathPushMailConfirmation.OnInit += OnInitPatchPushMailConfirmation;
        }
        
        CheckInit();
    }
    
    
    private void OnInitPatchPushMailConfirmation()
    {
        if (_pathPushMailConfirmation.Init == true)
        {
            _pathPushMailConfirmation.OnInit -= OnInitPatchPushMailConfirmation;
            CheckInit();
        }
    }
    

    
    private void CheckInit()
    {
        if (_pathPushMailConfirmation.Init == true)  
        {
            _pushMailConfirmation = _pathPushMailConfirmation.GetDKO<DKODataInfoT<AbsControllerPushMailConfirmation>>().Data;
        }
    }
    
    public void PushMailConfirmation()
    {
        OnStartPushMailConfirmation?.Invoke();
        
        var callback = _pushMailConfirmation.PushMailConfirmation();

        if (callback.IsGetDataCompleted == false) 
        {
            callback.OnGetDataCompleted += OnCheckPushMailConfirmation;
        }
        else
        {
            CheckPushMailConfirmation();
        }

        void OnCheckPushMailConfirmation()
        {
            callback.OnGetDataCompleted -= OnCheckPushMailConfirmation;
            CheckPushMailConfirmation();
        }

        void CheckPushMailConfirmation()
        {
            _userIsPushMailConfirmation = callback.GetData;
            OnCompletedPushMailConfirmation?.Invoke();
        }
    }
}
