using UnityEngine;

public class InitSdkParseServer : AbsTaskLoggerLoaderDataMono
{
    [SerializeField]
    private InitParseServerSDK _initSdk;
    
    protected override void StartLogic()
    {
        
        UpdatePercentage(50f);
        
        _storageLog.DebugLog(_storageTypeLog.GetKeyDefaultLog(), "- Начинаю иниц SDK Parse Server");
        
        _initSdk.InitSDK();
        
        _storageLog.DebugLog(_storageTypeLog.GetKeyDefaultLog(), "- SDK Parse Server инициализирован");
            
        UpdatePercentage(100f);
        UpdateStatus(TypeStatusTaskLoad.Comlite);
    }

    protected override void BreakTask()
    {
    
    }

    protected override void ResetStatusTask()
    {
    
    }
}