using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Parse;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Реализация отправки данных на Purse Server с возможностью DeepMarge
/// (через кастомный метод(Cloud Code) на самом  Purse Server)
/// В этой реализации не исп. ParseObject, т.к в нем тут нету смысла
/// </summary>
public class PushDataParseServerMargeCustomMethod : MonoBehaviour
{
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();
    
    /// <summary>
    /// Символ на который будет заменён символ _
    /// (при выгрузке надо продел. обратную опер. ОБЕЗАТЕЛЬНО)
    /// </summary>
    [SerializeField]
    private string _textPrivate = "BLA_";

    /// <summary>
    /// Указывать ли ссылку на пользователя
    /// (нужно для доп функционала на стороне Parse Server)
    /// </summary>
    [SerializeField]
    private bool _setUserRef = true;

    public GetServerRequestData<Task> SaveDataServer(string nameCollection, string nameDocument, Dictionary<string, object> data, bool isMargeData = true, float timeoutSec = 10)
    {
        int id = GetUniqueId();

        CallbackRequestDataWrapperT<Task> wrapperCallbackData = new CallbackRequestDataWrapperT<Task>(id);
        _idCallback.Add(id);
        
        ///На стороне сервира будет скрипт который будет считывать конфиги
        Dictionary<string, object> configpushData = new Dictionary<string, object>();
       
        ///На стороне сервира будет скрипт который будет проверять есть ли этот флаг, и если есть, то будет мержить даные
        if (isMargeData == true)
        {
            configpushData.Add("IsMerge", true);
        }
        
        configpushData.Add("CustomClassName", nameCollection);
        configpushData.Add("CustomId", nameDocument);

          
        Dictionary<string, object> convertCurrentData = new Dictionary<string, object>();

        if (_setUserRef == true)
        {

            string idUser = "";
#if UNITY_EDITOR
            if (ParseClient.Instance != null) ;
            {
                if (ParseClient.Instance.GetCurrentUser() != null) 
                {
                    idUser = ParseClient.Instance.GetCurrentUser().ObjectId;
                }
            }

            if (idUser == "")
            {
                idUser = "Tester";
            }
#else
            idUser = ParseClient.Instance.GetCurrentUser().ObjectId;
#endif
            
            
            // 1. Создаем структуру Pointer для пользователя
            var userPointer = new Dictionary<string, object>
            {
                { "__type", "Pointer" },
                { "className", "_User" }, // Для пользователей класс ВСЕГДА называется "_User"
                { "objectId", idUser} // ID пользователя
            };
   
            convertCurrentData.Add("UserRefPoint", userPointer);
        }
        
        
        //Нужен т.к на верхнем уровне Parse Server запрещает начинать наименование переменных с _
        foreach (var VARIABLE in data)
        {
            string key = VARIABLE.Key;

            // Если ключ на верхнем уровне начинается с '_', меняем его на '$'
            if (key.StartsWith("_"))
            {
                key = _textPrivate + key.TrimStart('_'); // Например: "_dataF" станет "$dataF"
            }

            convertCurrentData.Add(key, VARIABLE.Value);
        }
        
        Dictionary<string, object> pushData = new Dictionary<string, object>();
        //по этому ключу(вшит в код на сервере) будут параметры для отправки передоваться
        pushData.Add("ConfigPushData", configpushData);
        //по этому ключу будут сами отправленные данные
        pushData.Add("PushData", convertCurrentData);
        
        
        var taskData = ParseClient.Instance.CallCloudCodeFunctionAsync<Dictionary<string, object>>("SaveMarge", pushData);
  
        
        //var taskData = _myDocReference.SaveAsync();

        if (timeoutSec > 0)
        {
            UniTask.Void(async () =>
            {
                // Запускаем задачу-таймер, которая завершится через timeoutMs
                Task delayTask = Task.Delay((int)(timeoutSec * 1000));

                //Ожид. выполнение одной из задач
                Task completedTask = await Task.WhenAny(taskData, delayTask);

                // Возвращаемся в Main Thread Unity для работы с логами и колбэками
                await UniTask.SwitchToMainThread();

                if (_idCallback.Contains(id) == false)
                {
                    //Значит callback уже отработал
                    return;
                }

                // Проверяем, кто победил
                if (completedTask == taskData && taskData.Status == TaskStatus.RanToCompletion)
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                    wrapperCallbackData.Data.GetData = taskData;
                }
                else
                {
                    if (completedTask == taskData) // Сервер ответил, но там ошибка (например, Invalid field name)
                    {
                        Debug.Log(wrapperCallbackData.DataGet.GetData.Exception);
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = taskData;
                    }
                    else // Победил delayTask (таймаут)
                    {
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = Task.FromException(new Exception("Превышение времени ожидания ответа"));
                    }
                }

                // Эти строчки теперь ВЫПОЛНЯТСЯ ВСЕГДА и в Main Thread
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
                _idCallback.Remove(wrapperCallbackData.DataGet.IdMassage);
            });
        }
        else
        {
            UniTask.Void(async () =>
            {
                try
                {
                    await taskData; // Если тут ошибка, мы плавно прыгаем в catch
                }
                catch (Exception ex)
                {

                }

                // Возвращаемся в Main Thread Unity для работы с логами и колбэками
                await UniTask.SwitchToMainThread();

                if (taskData.IsCompleted == true && taskData.Status == TaskStatus.RanToCompletion)
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                }
                else
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                }

                wrapperCallbackData.Data.GetData = taskData;

                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();

                _idCallback.Remove(wrapperCallbackData.DataGet.IdMassage);
            });
        }

        wrapperCallbackData.Data.GetData = taskData;

        return wrapperCallbackData.DataGet;
    }
     
     
     
    private int GetUniqueId()
    {
        int id = 0;
        while (true)
        {
            id = Random.Range(0, Int32.MaxValue - 1);
            if (_idCallback.Contains(id) == false)
            {
                break;
            }
        }

        return id;
    }
    
}
