using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Нужен что бы указать контроллеру, данные для каких хранилищ нужно выгрузить у общ. хран с группировкой
/// </summary>
public class LoadDataServerSDControllerGroupGeneralData : AbsLogicControllerLoadDataServer
{
    public override bool IsInit => _isInit;
    private bool _isInit = false;
    public override event Action OnInit;
    
    [SerializeField]
    private GetDKOPatch _patchControllerLoadGroupGeneralData;
    
    private ControllerLoadGroupGeneralData _controllerLoadGroupGeneralData;

    /// <summary>
    /// Делать ли загрузку данных для всех хран. указынных в контроллере
    /// (если будет True, тогда указанные ключи ниже будут проигнорированы) 
    /// </summary>
    [SerializeField]
    private bool _isLoadAllStorage;
    
    /// <summary>
    /// Список ключей хранилищь, которые надо выгрузить
    /// </summary>
    [SerializeField]
    private List<GetDataSO_KeyStorageSD> _targetKeyStorage;
    
    private void Awake()
    {
        if (_patchControllerLoadGroupGeneralData.Init == false)
        {
            _patchControllerLoadGroupGeneralData.OnInit += OnInitGetDkoPatch;
        }
        
        CheckInit();
    }
    private void OnInitGetDkoPatch()
    {
        if (_patchControllerLoadGroupGeneralData.Init == true)
        {
            _patchControllerLoadGroupGeneralData.OnInit -= OnInitGetDkoPatch;
            CheckInit();
        }
    }

    private void CheckInit()
    {
        if (_patchControllerLoadGroupGeneralData.Init == true)
        {
            _controllerLoadGroupGeneralData = _patchControllerLoadGroupGeneralData.GetDKO<DKODataInfoT<ControllerLoadGroupGeneralData>>().Data;
            Init();
        }
    }

    private void Init()
    {
        _isInit = true;
        OnInit?.Invoke();
    }

    public override GetServerRequestData<DataAbsLogicControllerLoadDataServer> StartLoad()
    {
        CallbackRequestDataWrapperT<DataAbsLogicControllerLoadDataServer> wrapperCallbackData = new CallbackRequestDataWrapperT<DataAbsLogicControllerLoadDataServer>(0);
        wrapperCallbackData.Data.GetData = new DataAbsLogicControllerLoadDataServer();
        
        TaskInfo task = new TaskInfo("Загрузка данных с сервера для контроллера группировки");

        GetServerRequestData<CallbackDataLogicGroupLoad> callback;
        
        if (_isLoadAllStorage == true)
        {
            callback = _controllerLoadGroupGeneralData.LoadAllStorage(task);
        }
        else
        {
            List<KeyStorageSD> keys = new List<KeyStorageSD>();
            foreach (var VARIABLE in _targetKeyStorage)
            {
                keys.Add(VARIABLE.GetData());
            }

            callback = _controllerLoadGroupGeneralData.LoadDataStorage(keys, task);
        }
        
        
        if (callback.IsGetDataCompleted == false)
        {
            callback.OnGetDataCompleted += OnGetDataCompleted;
        }
        else
        {
            GetDataCompleted();
        }
        
        void OnGetDataCompleted()
        {
            if (callback.IsGetDataCompleted == true)
            {
                callback.OnGetDataCompleted -= OnGetDataCompleted;
                GetDataCompleted();
            }
        }
        
        void GetDataCompleted()
        {
            bool statusServerOk = true;

            foreach (var VARIABLE in _controllerLoadGroupGeneralData.ListCallbackStatusStorageServer)
            {
                if (_controllerLoadGroupGeneralData.ListCallbackStatusStorageServer[VARIABLE.Key] != StatusCallBackServer.Ok)
                {
                    statusServerOk = false;
                    break;
                }
            }

            
            //Если все статусы Ок у всех обьектов(всем пришли данные и все нормально), тогда загрузка данных с сервера закончилась(УРА) 
            if (statusServerOk == true)
            {
                //значит все данные пришли во все хран.и были обработаны(можно продолжать)
                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                wrapperCallbackData.Data.GetData.UserIsLoadDataServer = new DataIsContinue(true);
                wrapperCallbackData.Data.GetData.InvokeCompletedLoadDataServer();
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
            }
            else
            {
                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                wrapperCallbackData.Data.GetData.UserIsLoadDataServer = new DataIsContinue(false,"Ошибка при получении данных с сервера. Попробуйте позже");
                wrapperCallbackData.Data.GetData.InvokeCompletedLoadDataServer();
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
            }
        }

        return wrapperCallbackData.DataGet;
    }
    
}
