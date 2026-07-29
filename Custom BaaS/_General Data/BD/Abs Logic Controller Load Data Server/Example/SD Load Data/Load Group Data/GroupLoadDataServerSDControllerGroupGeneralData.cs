using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Если класс LoadDataServerSDControllerGroupGeneralData нужен что бы загр опр группу данных из опр места
/// Тут же релизация загрузки группы из нескольких LoadDataServerSDControllerGroupGeneralData 
/// </summary>
public class GroupLoadDataServerSDControllerGroupGeneralData : AbsLogicControllerLoadDataServer
{
    [SerializeField]
    private List<LoadDataServerSDControllerGroupGeneralData> _listLoadGroupDataServer;

    public override bool IsInit => _isInit;
    private bool _isInit = false;
    public override event Action OnInit;

    private void Awake()
    {
        List<LoadDataServerSDControllerGroupGeneralData> _buffer = new List<LoadDataServerSDControllerGroupGeneralData>();
        bool _isStart = false;
        
        StartLogic();

        void StartLogic()
        {
            _isStart = true;

            foreach (var VARIABLE in _listLoadGroupDataServer)
            {
                if (VARIABLE.IsInit == false)
                {
                    _buffer.Add(VARIABLE);
                    VARIABLE.OnInit += CheckInitCompleted;
                }

            }

            _isStart = false;

            CheckInitCompleted();
        }

        void CheckInitCompleted()
        {
            if (_isStart == false) 
            {
                int targetCount = _buffer.Count;
                for (int i = 0; i < targetCount; i++)
                {
                    if (_buffer[i].IsInit == true)
                    {
                        _buffer[i].OnInit -= CheckInitCompleted;
                        _buffer.RemoveAt(i);
                        
                        i--;
                        targetCount--;
                    }
                }

                if (_buffer.Count == 0)
                {
                    InitCompleted();
                }
            }
        }
        
        void InitCompleted()
        {
            _isInit = true;
            OnInit?.Invoke();
        }
    }
    
    public override GetServerRequestData<DataAbsLogicControllerLoadDataServer> StartLoad()
    {
        CallbackRequestDataWrapperT<DataAbsLogicControllerLoadDataServer> wrapperCallbackData = new CallbackRequestDataWrapperT<DataAbsLogicControllerLoadDataServer>(0);
        wrapperCallbackData.Data.GetData = new DataAbsLogicControllerLoadDataServer();
        
        //нужна, что бы не делать ещё один список с ответами
        bool statusServerOk = true;
        
        Start();
        
        void Start()
        {
            bool isStart = false;

            List<GetServerRequestData<DataAbsLogicControllerLoadDataServer>> listCallback = new List<GetServerRequestData<DataAbsLogicControllerLoadDataServer>>();

            foreach (var VARIABLE in _listLoadGroupDataServer)
            {
                var callback = VARIABLE.StartLoad();

                if (callback.IsGetDataCompleted == false)
                {
                    callback.OnGetDataCompleted += CheckSetLoadData;
                    listCallback.Add(callback);
                }
            }

            isStart = true;

            CheckSetLoadData();

            //Ищю тех кто ещё не уст. запросы на загрузку данных с сервера
            void CheckSetLoadData()
            {
                if (isStart == true)
                {
                    int targetCount = listCallback.Count;
                    for (int i = 0; i < targetCount; i++)
                    {
                        if (listCallback[i].IsGetDataCompleted == true)
                        {
                            if (statusServerOk == true && listCallback[i].StatusServer != StatusCallBackServer.Ok)
                            {
                                statusServerOk = false;
                            }

                            listCallback[i].OnGetDataCompleted -= CheckSetLoadData;
                            listCallback.RemoveAt(i);


                            i--;
                            targetCount--;
                        }
                    }

                    if (listCallback.Count == 0)
                    {
                        CompletedSetLoadStorage();
                    }
                }
            }

            //Все хранилища установили запросы на загрузку данных с сервера
            void CompletedSetLoadStorage()
            {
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
        }

        return wrapperCallbackData.DataGet;
    }
}
