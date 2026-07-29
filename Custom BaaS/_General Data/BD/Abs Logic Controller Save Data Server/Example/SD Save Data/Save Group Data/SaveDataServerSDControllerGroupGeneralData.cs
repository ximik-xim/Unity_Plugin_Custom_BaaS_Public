using System;
using System.Collections.Generic;
using UnityEngine;
public class SaveDataServerSDControllerGroupGeneralData : AbsLogicControllerSaveDataServer
{
    public override bool IsInit => _isInit;
    private bool _isInit = false;
    public override event Action OnInit;
    
    [SerializeField]
    private GetDKOPatch _patchControllerSaveGroupGeneralData;
    
    private ControllerSaveGroupGeneralData _controllerSaveGroupGeneralData;
    
    /// <summary>
    /// Делать ли сохр данных для всех хран. указынных в контроллере
    /// (если будет True, тогда указанные ключи ниже будут проигнорированы) 
    /// </summary>
    [SerializeField]
    private bool _isSaveAllStorage;
    
    /// <summary>
    /// Список ключей хранилищь, которые надо сохранить
    /// </summary>
    [SerializeField]
    private List<GetDataSO_KeyStorageSD> _targetKeyStorage;
    
    private void Awake()
    {
        if (_patchControllerSaveGroupGeneralData.Init == false)
        {
            _patchControllerSaveGroupGeneralData.OnInit += OnInitGetDkoPatch;
        }
        
        CheckInit();
    }
    private void OnInitGetDkoPatch()
    {
        if (_patchControllerSaveGroupGeneralData.Init == true)
        {
            _patchControllerSaveGroupGeneralData.OnInit -= OnInitGetDkoPatch;
            CheckInit();
        }
    }

    private void CheckInit()
    {
        if (_patchControllerSaveGroupGeneralData.Init == true)
        {
            _controllerSaveGroupGeneralData = _patchControllerSaveGroupGeneralData.GetDKO<DKODataInfoT<ControllerSaveGroupGeneralData>>().Data;
            Init();
        }
    }

    private void Init()
    {
        _isInit = true;
        OnInit?.Invoke();
    }

    public override GetServerRequestData<DataAbsLogicControllerSaveDataServer> StartSave()
    {
        CallbackRequestDataWrapperT<DataAbsLogicControllerSaveDataServer> wrapperCallbackData = new CallbackRequestDataWrapperT<DataAbsLogicControllerSaveDataServer>(0);
        wrapperCallbackData.Data.GetData = new DataAbsLogicControllerSaveDataServer();
        
        TaskInfo task = new TaskInfo("Загрузка данных с сервера для контроллера группировки");

        GetServerRequestData<CallbackDataLogicGroupSave> callback;
        
        if (_isSaveAllStorage == true)
        {
            callback = _controllerSaveGroupGeneralData.SaveAllStorage(task);
        }
        else
        {
            List<KeyStorageSD> keys = new List<KeyStorageSD>();
            foreach (var VARIABLE in _targetKeyStorage)
            {
                keys.Add(VARIABLE.GetData());
            }

            callback = _controllerSaveGroupGeneralData.SaveDataStorage(keys, task);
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
            if (callback.IsGetDataCompleted==true)
            {
                callback.OnGetDataCompleted -= OnGetDataCompleted;
                GetDataCompleted();
            }
        }

        void GetDataCompleted()
        {
            bool statusServerOk = true;

            foreach (var VARIABLE in _controllerSaveGroupGeneralData.ListCallbackStatusStorageServer)
            {
                if (_controllerSaveGroupGeneralData.ListCallbackStatusStorageServer[VARIABLE.Key] != StatusCallBackServer.Ok)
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
                wrapperCallbackData.Data.GetData.UserIsSaveDataServer = new DataIsContinue(true);
                wrapperCallbackData.Data.GetData.InvokeCompletedLoadDataServer();
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
            }
            else
            {
                wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                wrapperCallbackData.Data.GetData.UserIsSaveDataServer = new DataIsContinue(false, "Ошибка при сохр. данных на сервер. Попробуйте позже");
                wrapperCallbackData.Data.GetData.InvokeCompletedLoadDataServer();
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
            }
        }
        
        
        return  wrapperCallbackData.DataGet;
    }
}
