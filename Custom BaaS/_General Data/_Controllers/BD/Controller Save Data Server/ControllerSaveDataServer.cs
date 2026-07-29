using System;
using UnityEngine;

public class ControllerSaveDataServer : MonoBehaviour
{
    public bool IsInit => _isInit;
    private bool _isInit = false;
    public event Action OnInit;
    
    public event Action OnStartLoadDataServer;

    /// <summary>
    /// Конкретная реализация будет определять как, кому и где загружать данные с сервера
    /// А тут буду просто итоговый вывод делать(удалось загр. данные или нет)
    /// </summary>
    [SerializeField]
    private AbsLogicControllerSaveDataServer _saveDataServer;
    
    /// <summary>
    /// Если True - значит данные были успешно загружены с свервера
    /// Если False - значит что то пошло не так и данные не были заргужены с сервера
    /// </summary>
    public DataIsContinue UserIsSaveDataServer => _userIsSaveDataServer;
    private DataIsContinue _userIsSaveDataServer;
    public event Action OnCompletedSaveDataServer;

    private void Awake()
    {
        if (_saveDataServer.IsInit == false)
        {
            _saveDataServer.OnInit += OnInitControllerSaveDataServer;
        }
        else
        {
            Init();    
        }
    }

    private void OnInitControllerSaveDataServer()
    {
        if (_saveDataServer.IsInit == true)
        {
            _saveDataServer.OnInit -= OnInitControllerSaveDataServer;
            Init();    
        }
    }

    private void Init()
    {
        _isInit = true;
        OnInit?.Invoke();
    }
    

    public GetServerRequestData<DataAbsLogicControllerSaveDataServer> SaveDataServer()
    {
        OnStartLoadDataServer?.Invoke();

        var callbackSaveData = _saveDataServer.StartSave();
        
        if (callbackSaveData.GetData.IsCompletedSaveDataSever == false)
        {
            callbackSaveData.GetData.OnCompletedSaveDataServer += OnCompletedSaveDataServerLocal;
        }
        else
        {
            Complited();
        }
        
        void OnCompletedSaveDataServerLocal()
        {
            if (callbackSaveData.GetData.IsCompletedSaveDataSever == true)
            {
                callbackSaveData.GetData.OnCompletedSaveDataServer -= OnCompletedSaveDataServerLocal;
                Complited();
            }
        }

        void Complited()
        {
            _userIsSaveDataServer = callbackSaveData.GetData.UserIsSaveDataServer;
            OnCompletedSaveDataServer?.Invoke();
        }

        return callbackSaveData;
    }
}
