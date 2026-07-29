using Firebase;
using UnityEngine;
using UnityEngine.UI;

public class TaskLoggerInitSdkFirebase : AbsTaskLoggerLoaderDataMono
{
    [SerializeField]
    private InitSdkFirebase _initSdkFirebase;

    [SerializeField]
    private GameObject _panelError;

    [SerializeField]
    private Text _textError;

    protected override void StartLogic()
    {
        
        UpdatePercentage(50f);
        
        _storageLog.DebugLog(_storageTypeLog.GetKeyDefaultLog(), "- Начинаю иниц SDK Firebase");
        
        _initSdkFirebase.OnUpdateDependencyStatus += OnUpdateDependencyStatus;
        _initSdkFirebase.InitSdk();
    }

    private void OnUpdateDependencyStatus()
    {
        _initSdkFirebase.OnUpdateDependencyStatus -= OnUpdateDependencyStatus;
        if (_initSdkFirebase.DependencyStatus == DependencyStatus.Available)
        {
            _storageLog.DebugLog(_storageTypeLog.GetKeyDefaultLog(), "- Все зависимости Firebase установлены");
            
            UpdatePercentage(100f);
            UpdateStatus(TypeStatusTaskLoad.Comlite);
        }
        else
        {
            _storageLog.DebugLog(_storageTypeLog.GetKeyDefaultLog(), $"- Не удалось устранить все зависимости Firebase: {_initSdkFirebase.DependencyStatus}");
            
            _panelError.SetActive(true);
            _textError.text = $"Не удалось устранить все зависимости Firebase: {_initSdkFirebase.DependencyStatus}";
            
            UpdatePercentage(90f);
            UpdateStatus(TypeStatusTaskLoad.FatalError);
        }
    }


    protected override void BreakTask()
    {
    
    }

    protected override void ResetStatusTask()
    {
    
    }
}
