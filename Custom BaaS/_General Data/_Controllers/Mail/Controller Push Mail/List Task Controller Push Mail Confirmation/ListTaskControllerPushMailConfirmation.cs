using UnityEngine;

public class ListTaskControllerPushMailConfirmation : MonoBehaviour
{
    [SerializeField]
    private DKOKeyAndTargetAction _dkoStartWaitRequest;
    [SerializeField]
    private LogicListTaskDKO _taskStartWaitRequest;
    
    [SerializeField]
    private DKOKeyAndTargetAction _dkoCallbackRequest;
    [SerializeField]
    private LogicListTaskDKO _taskCallbackRequest;
    
    [SerializeField]
    private DKOKeyAndTargetAction _dkoCallbackOk;
    [SerializeField]
    private LogicListTaskDKO _taskCallbackOk;
    
    [SerializeField]
    private DKOKeyAndTargetAction _dkoCallbackError;
    [SerializeField]
    private LogicListTaskDKO _taskStartCallbackError;
    
    [Header("Controller")]
    
    [SerializeField]
    private ControllerPushMailConfirmation _controller;

    private void Awake()
    {
        _controller.OnStartPushMailConfirmation += OnStart;
        _controller.OnCompletedPushMailConfirmation += CallbackRequest;
    }
    
    private void OnStart()
    {
        _taskStartWaitRequest.StartAction(_dkoStartWaitRequest);
    }

    private void CallbackRequest()
    {
        _taskCallbackRequest.StartAction(_dkoCallbackRequest);

        if (_controller.UserIsPushMailConfirmation.IsContinue == true)
        {
            _taskCallbackOk.StartAction(_dkoCallbackOk);
        }
        else
        {
            _taskStartCallbackError.StartAction(_dkoCallbackError);
        }
        
    }
    
    private void OnDestroy()
    {
        _controller.OnStartPushMailConfirmation -= OnStart;
        _controller.OnCompletedPushMailConfirmation -= CallbackRequest;
    }
}
