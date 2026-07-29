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
/// т.к в отличии от Firestore обьект ParseObject это не просто тупой Dictinary<string,obj>,
/// он несколько задач, к примеру он отслеживает какие данные были изменены, и только те данные которые были изменены отпр на сервер
/// (правда реализовано это тупо есть тек. словарь, а есть словарь в который запис. переменые которые перед чере [ключ] = знач,
/// и вот этот второй словарь и отправляеться на сервер, а сервера в callback я получаю ответ, и в ParseObject(внутри его логики)
/// тупо меняються местами переменные переменные с отпр. словаря засовываються в тек. словарь)
/// По этому в моей схеме(где каждый раз при отправке в ParseObject засовываю Dictinary<string,obj> как такого смысла в ParseObject нет,
/// но на будующее оставлю этот класс как набросок)
/// 
/// По этой причине его нужно сделать глобальным для сохр и выгрузки
/// По этому эти 2 метода обьеденены в 1 класс(а не разнесены по 2 разным классам)
///
/// И да релизовать DeepMarge через триггер у дефолтного метода SaveAsync не удалось
/// </summary>
public class TestSaveDataParseServerDontMarge : MonoBehaviour
{
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallbackSave = new List<int>();
    
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallbackLoad = new List<int>();

    private ParseObject _myDocReference;
    
    /// <summary>
    /// Символ на который будет заменён символ _
    /// (при выгрузке надо продел. обратную опер. ОБЕЗАТЕЛЬНО)
    /// </summary>
    [SerializeField]
    private string _textPrivate = "BLA_";

    [SerializeField]
    private AbsGetNameCollectionAndDocument _getNameCollectionAndDocument;
    
    /// <summary>
    /// Указывать ли ссылку на пользователя
    /// (нужно для доп функционала на стороне Parse Server)
    /// </summary>
    [SerializeField]
    private bool _setUserRef = true;
    
    private void Start()
    {
        _myDocReference = new ParseObject(_getNameCollectionAndDocument.GetNameCollection);
        //Как только уст. ObjectId вручную, сразу делаеться запрос на выгрузку данных по этому ID
        //и если нету Document с таким ID, он автоматически его создаст
        _myDocReference.ObjectId = _getNameCollectionAndDocument.GetNameDocument;
    }
    
    /// <summary>
    /// Будет исп. глобальный ParseObject и засунет в него данные(лучше, т.к выполняет ряд задач)
    /// data - сами отправляемые данные
    /// 
    /// TimeoutSec - время через которое верну Error, если не прийдет ответ от сервера
    /// Если будет выставлен в 0, то значит отключит время ожидание
    /// </summary>
    /// <returns></returns>
    public GetServerRequestData<Task> SaveDataServer(Dictionary<string, object> data, float timeoutSec = 10)
    {
        int id = GetUniqueIdSave();
    
        CallbackRequestDataWrapperT<Task> wrapperCallbackData = new CallbackRequestDataWrapperT<Task>(id);
        _idCallbackSave.Add(id);
        
        Dictionary<string, object> convertCurrentData = new Dictionary<string, object>();

        if (_setUserRef == true)
        {
            // 1. Создаем структуру Pointer для пользователя
            var userPointer = new Dictionary<string, object>
            {
                { "__type", "Pointer" },
                { "className", "_User" }, // Для пользователей класс ВСЕГДА называется "_User"
                { "objectId",  ParseClient.Instance.GetCurrentUser().ObjectId } // ID пользователя
            };

            convertCurrentData.Add("UserRefPoint", userPointer);
        }
        
         foreach (var VARIABLE in data)
         {
             string key = VARIABLE.Key;
    
             // Если ключ на верхнем уровне начинается с '_', меняем его на '$'
             if (key.StartsWith("_"))
             {
                 key = _textPrivate + key.TrimStart('_'); // Например: "_dataF" станет "$dataF"
             }
             
             _myDocReference[VARIABLE.Key] = VARIABLE.Value;
         }
        
        var taskData = _myDocReference.SaveAsync();
    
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
    
                if (_idCallbackSave.Contains(id) == false)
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
                _idCallbackSave.Remove(wrapperCallbackData.DataGet.IdMassage);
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
    
                _idCallbackSave.Remove(wrapperCallbackData.DataGet.IdMassage);
            });
        }
    
        wrapperCallbackData.Data.GetData = taskData;
    
        return wrapperCallbackData.DataGet;
    }

  
    /// <summary>
    /// Создаст локально новый ParseObject и засунет в него данные(он будет исп. тупо как обертка)
    /// nameCollection - имя коллекции (в Parse это таблица)
    /// nameDocument - имя документа (в Parse это ObjectID)
    /// data - сами отправляемые данные
    /// 
    /// TimeoutSec - время через которое верну Error, если не прийдет ответ от сервера
    /// Если будет выставлен в 0, то значит отключит время ожидание
    /// </summary>
    /// <returns></returns>
     private GetServerRequestData<Task> SaveDataServer(string nameCollection, string nameDocument, Dictionary<string, object> data, float timeoutSec = 10)
    {
        int id = GetUniqueIdSave();

        CallbackRequestDataWrapperT<Task> wrapperCallbackData = new CallbackRequestDataWrapperT<Task>(id);
        _idCallbackSave.Add(id);
    
        ParseObject myDocReference = new ParseObject(nameCollection);
        myDocReference.ObjectId = nameDocument;

        //Нужен т.к на верхнем уровне Parse Server запрещает начинать наименование переменных с _
        foreach (var VARIABLE in data)
        {
            string key = VARIABLE.Key;

            // Если ключ на верхнем уровне начинается с '_', меняем его на '$'
            if (key.StartsWith("_"))
            {
                key = _textPrivate + key.TrimStart('_'); // Например: "_dataF" станет "$dataF"
            }

            myDocReference[key] = VARIABLE.Value;
        }

        var taskData = myDocReference.SaveAsync();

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

                if (_idCallbackSave.Contains(id) == false)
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
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = taskData;
                    }
                    else // Победил delayTask (таймаут)
                    {
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData =
                            Task.FromException(new Exception("Превышение времени ожидания ответа"));
                    }
                }

                // Эти строчки теперь ВЫПОЛНЯТСЯ ВСЕГДА и в Main Thread
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
                _idCallbackSave.Remove(wrapperCallbackData.DataGet.IdMassage);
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

                _idCallbackSave.Remove(wrapperCallbackData.DataGet.IdMassage);
            });
        }

        wrapperCallbackData.Data.GetData = taskData;

        return wrapperCallbackData.DataGet;
    }


    /// <summary>
    /// Загружает даные с сервера
    /// Использует глобальную переменную _myDocReference
    /// 
    /// TimeoutSec - время через которое верну Error, если не прийдет ответ от сервера
    /// Если будет выставлен в 0, то значит отключит время ожидание
    /// </summary>
    /// <returns></returns>
    public GetServerRequestData<Task<ParseObject>> LoadDataServer(float timeoutSec = 10)
    {
        int id = GetUniqueIdLoad();

        CallbackRequestDataWrapperT<Task<ParseObject>> wrapperCallbackData = new CallbackRequestDataWrapperT<Task<ParseObject>>(id);
        _idCallbackLoad.Add(id);

        var taskData = _myDocReference.FetchAsync();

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

                if (_idCallbackLoad.Contains(id) == false)
                {
                    //Значит callback уже отработал
                    return;
                }

                // Проверяем, кто победил
                if (completedTask == taskData && taskData.Status == TaskStatus.RanToCompletion)
                {
                    _myDocReference = taskData.Result;
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                    wrapperCallbackData.Data.GetData = taskData;
                }
                else
                {
                    if (completedTask == taskData) // Сервер ответил, но там ошибка (например, Invalid field name)
                    {
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = taskData;
                    }
                    else // Победил delayTask (таймаут)
                    {
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData =
                            Task.FromException<ParseObject>(new Exception("Превышение времени ожидания ответа"));
                    }
                }

                // Эти строчки теперь ВЫПОЛНЯТСЯ ВСЕГДА и в Main Thread
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
                _idCallbackLoad.Remove(wrapperCallbackData.DataGet.IdMassage);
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
                    _myDocReference = taskData.Result;
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                }
                else
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                }

                wrapperCallbackData.Data.GetData = taskData;

                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();

                _idCallbackLoad.Remove(wrapperCallbackData.DataGet.IdMassage);
            });
        }

        wrapperCallbackData.Data.GetData = taskData;

        return wrapperCallbackData.DataGet;
    }

    /// <summary>
    /// Загружает даные с сервера
    /// Использует лольно созданный ParseObject (чисто как обертку)
    /// 
    /// TimeoutSec - время через которое верну Error, если не прийдет ответ от сервера
    /// Если будет выставлен в 0, то значит отключит время ожидание
    /// </summary>
    /// <returns></returns>
    public GetServerRequestData<Task<ParseObject>> LoadDataServer(string nameCollection, string nameDocument, float timeoutSec = 10)
    {
        int id = GetUniqueIdLoad();
        
        CallbackRequestDataWrapperT<Task<ParseObject>> wrapperCallbackData = new CallbackRequestDataWrapperT<Task<ParseObject>>(id);
        _idCallbackLoad.Add(id);

        ParseObject myDocReference = new ParseObject(nameCollection);
        myDocReference.ObjectId = nameDocument;
        
        var taskData = myDocReference.FetchAsync();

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
                
                if (_idCallbackLoad.Contains(id) == false)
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
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = taskData;
                    }
                    else // Победил delayTask (таймаут)
                    {
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = Task.FromException<ParseObject>(new Exception("Превышение времени ожидания ответа"));
                    }
                }
                Debug.Log("P 600");

                // Эти строчки теперь ВЫПОЛНЯТСЯ ВСЕГДА и в Main Thread
                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();
                _idCallbackLoad.Remove(wrapperCallbackData.DataGet.IdMassage);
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

                _idCallbackLoad.Remove(wrapperCallbackData.DataGet.IdMassage);
            });
        }
        
         wrapperCallbackData.Data.GetData = taskData;

        return wrapperCallbackData.DataGet;
    }


    void ExampleLoadV1()
    {
        var datacallback = LoadDataServer("TestCol", "testDoc");
    
    
        if (datacallback.IsGetDataCompleted == false) 
        {
            datacallback.OnGetDataCompleted += OnGetDataCompleted;    
        }
        else
        {
            GetDataCompleted();
        }
        
        void OnGetDataCompleted()
        {
            datacallback.OnGetDataCompleted -= OnGetDataCompleted;
            GetDataCompleted();
        }
    
        void GetDataCompleted()
        {
            Debug.Log("Статус ответа " + datacallback.StatusServer);
            Debug.Log(datacallback.GetData.Exception);
    
    
            Dictionary<string, object> data = new Dictionary<string, object>();
            
            //обратно обрезаем строку
            foreach (var VARIABLE in datacallback.GetData.Result) 
            {
                string key = VARIABLE.Key;
                if (key.StartsWith(_textPrivate) == true)  
                {
                    key = "_" + key.Substring(_textPrivate.Length);
                }
                
                data.Add(key, VARIABLE.Value);
            }
    
            SD_CustomSaveDataMethod.PrintNoSqlData(data);
            //_testData = SD_CustomSaveDataMethod.ConvertNoSqlToClass<ExampleTestDataNoSql>(data);
        }
    }
    
    
    void ExampleLoadV2()
    {
        var datacallback = LoadDataServer();
    
    
        if (datacallback.IsGetDataCompleted == false) 
        {
            datacallback.OnGetDataCompleted += OnGetDataCompleted;    
        }
        else
        {
            GetDataCompleted();
        }
        
        void OnGetDataCompleted()
        {
            datacallback.OnGetDataCompleted -= OnGetDataCompleted;
            GetDataCompleted();
        }
    
        void GetDataCompleted()
        {
            Debug.Log("Статус ответа " + datacallback.StatusServer);
            Debug.Log(datacallback.GetData.Exception);
    
    
            Dictionary<string, object> data = new Dictionary<string, object>();
            
            //обратно обрезаем строку
            foreach (var VARIABLE in datacallback.GetData.Result) 
            {
                string key = VARIABLE.Key;
                if (key.StartsWith(_textPrivate) == true)  
                {
                    key = "_" + key.Substring(_textPrivate.Length);
                }
                
                data.Add(key, VARIABLE.Value);
            }
    
            SD_CustomSaveDataMethod.PrintNoSqlData(data);
            //_testData = SD_CustomSaveDataMethod.ConvertNoSqlToClass<ExampleTestDataNoSql>(data);
        }
    }



    private int GetUniqueIdSave()
    {
        int id = 0;
        while (true)
        {
            id = Random.Range(0, Int32.MaxValue - 1);
            if (_idCallbackSave.Contains(id) == false)
            {
                break;
            }
        }

        return id;
    }
    
    private int GetUniqueIdLoad()
    {
        int id = 0;
        while (true)
        {
            id = Random.Range(0, Int32.MaxValue - 1);
            if (_idCallbackLoad.Contains(id) == false)
            {
                break;
            }
        }

        return id;
    }
}