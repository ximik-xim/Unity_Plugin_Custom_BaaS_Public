using System;
using Firebase;
using UnityEngine;

public class ControllerCheckMailConfirmation : MonoBehaviour
{
    [SerializeField]
    private GetDKOPatch _pathCheckMailConfirmation;
    private AbsControllerCheckMailConfirmation _checkMailConfirmation;
    
    public event Action OnStartCheckMailConfirmation;

    /// <summary>
    /// Результат попытки отправить письмо подтверждения
    /// CallBackServer - это итоговый результат, если он Error, то на UserIsPushMailConfirmation смотреть даже нет смысла
    /// </summary>
    public StatusCallBackServer CallBackServer => _callBackServer;
    private StatusCallBackServer _callBackServer;
    /// <summary>
    /// Подтвержден ли mail (имеет смысл, только если CallBackServer == ок)
    /// Если True - значит маил подтвержден
    /// Если False - значит маил не подтвержден
    /// </summary>
    public DataIsContinue UserIsCheckMailConfirmation => _userIsCheckMailConfirmation;
    private DataIsContinue _userIsCheckMailConfirmation;
    public event Action OnCompletedCheckMailConfirmation;

    private void Awake()
    {
        if (_pathCheckMailConfirmation.Init == false)
        {
            _pathCheckMailConfirmation.OnInit += OnInitPatchCheckMailConfirmation;
        }
        
        CheckInit();
    }
    
    
    private void OnInitPatchCheckMailConfirmation()
    {
        if (_pathCheckMailConfirmation.Init == true)
        {
            _pathCheckMailConfirmation.OnInit -= OnInitPatchCheckMailConfirmation;
            CheckInit();
        }
    }
    

    
    private void CheckInit()
    {
        if (_pathCheckMailConfirmation.Init == true)  
        {
            _checkMailConfirmation = _pathCheckMailConfirmation.GetDKO<DKODataInfoT<AbsControllerCheckMailConfirmation>>().Data;
        }
    }
    
    public void CheckMailConfirmation()
    {
        OnStartCheckMailConfirmation?.Invoke();
        
        var callback = _checkMailConfirmation.CheckMailConfirmation();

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
            _callBackServer = callback.StatusServer;

            _userIsCheckMailConfirmation = callback.GetData;
            OnCompletedCheckMailConfirmation?.Invoke();
        }
    }
}
