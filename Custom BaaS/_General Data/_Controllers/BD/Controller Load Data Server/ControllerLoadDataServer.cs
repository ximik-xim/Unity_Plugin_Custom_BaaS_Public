using System;
using UnityEngine;

/// <summary>
/// Нужен что бы выгружать данные с сервера
/// (а какие данные и как, опр. уже абстракция)
/// </summary>
public class ControllerLoadDataServer : MonoBehaviour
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
    private AbsLogicControllerLoadDataServer _loadDataServer;
    
    /// <summary>
    /// Если True - значит данные были успешно загружены с свервера
    /// Если False - значит что то пошло не так и данные не были заргужены с сервера
    /// </summary>
    public DataIsContinue UserIsLoadDataServer => _userIsLoadDataServer;
    private DataIsContinue _userIsLoadDataServer;
    public event Action OnCompletedLoadDataServer;

    private void Awake()
    {
        if (_loadDataServer.IsInit == false)
        {
            _loadDataServer.OnInit += OnInitControllerLoadDataServer;
        }
        else
        {
            Init();    
        }
    }

    private void OnInitControllerLoadDataServer()
    {
        if (_loadDataServer.IsInit == true)
        {
            _loadDataServer.OnInit -= OnInitControllerLoadDataServer;
            Init();    
        }
    }

    private void Init()
    {
        _isInit = true;
        OnInit?.Invoke();
    }
    

    public GetServerRequestData<DataAbsLogicControllerLoadDataServer> LoadDataServer()
    {
        OnStartLoadDataServer?.Invoke();

        var callbackLoadData = _loadDataServer.StartLoad();
        
        if (callbackLoadData.GetData.IsCompletedLoadDataSever == false)
        {
            callbackLoadData.GetData.OnCompletedLoadDataServer += OnCompletedLoadDataServerLocal;
        }
        else
        {
            Complited();
        }
        
        void OnCompletedLoadDataServerLocal()
        {
            if (callbackLoadData.GetData.IsCompletedLoadDataSever == true)
            {
                callbackLoadData.GetData.OnCompletedLoadDataServer -= OnCompletedLoadDataServerLocal;
                Complited();
            }
        }

        void Complited()
        {
            _userIsLoadDataServer = callbackLoadData.GetData.UserIsLoadDataServer;
            OnCompletedLoadDataServer?.Invoke();
        }

        return callbackLoadData;
    }
}

