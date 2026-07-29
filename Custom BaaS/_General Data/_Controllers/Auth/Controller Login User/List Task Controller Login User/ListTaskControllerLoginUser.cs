using UnityEngine;

public class ListTaskControllerLoginUser : MonoBehaviour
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
    private ControllerLoginUser _controller;

    private void Awake()
    {
        _controller.OnStartLoginUser += OnStart;
        _controller.OnCompletedLoginUser += CallbackRequest;
    }
    
    private void OnStart()
    {
        _taskStartWaitRequest.StartAction(_dkoStartWaitRequest);
    }

    private void CallbackRequest()
    {
        _taskCallbackRequest.StartAction(_dkoCallbackRequest);

        if (_controller.UserIsLogin.IsContinue == true)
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
        _controller.OnStartLoginUser -= OnStart;
        _controller.OnCompletedLoginUser -= CallbackRequest;
    }
}
