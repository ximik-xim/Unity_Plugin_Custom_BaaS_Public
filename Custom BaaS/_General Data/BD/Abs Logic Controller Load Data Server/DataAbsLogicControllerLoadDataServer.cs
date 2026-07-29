using System;
using UnityEngine;

public class DataAbsLogicControllerLoadDataServer 
{
    /// <summary>
    /// Если True - значит данные были успешно загружены с свервера
    /// Если False - значит что то пошло не так и данные не были заргужены с сервера
    /// </summary>
    public DataIsContinue UserIsLoadDataServer;
    
    public bool IsCompletedLoadDataSever => _isCompletedLoadDataSever;
    private bool _isCompletedLoadDataSever = false;
    public event Action OnCompletedLoadDataServer;

    public void InvokeCompletedLoadDataServer()
    {
        _isCompletedLoadDataSever = true;
        OnCompletedLoadDataServer?.Invoke();
    }

}