using System;
using UnityEngine;

public class DataAbsLogicControllerSaveDataServer
{
    /// <summary>
    /// Если True - значит данные были успешно загружены с свервера
    /// Если False - значит что то пошло не так и данные не были заргужены с сервера
    /// </summary>
    public DataIsContinue UserIsSaveDataServer;

    public bool IsCompletedSaveDataSever => _isCompletedSaveDataSever;
    private bool _isCompletedSaveDataSever = false;
    public event Action OnCompletedSaveDataServer;

    public void InvokeCompletedLoadDataServer()
    {
        _isCompletedSaveDataSever = true;
        OnCompletedSaveDataServer?.Invoke();
    }
}
