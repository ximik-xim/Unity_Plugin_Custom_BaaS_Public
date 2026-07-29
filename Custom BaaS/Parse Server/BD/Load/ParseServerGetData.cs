using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Parse;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Реализация получения данных с Purse Server
/// В этой реализации не исп. ParseObject, т.к в нем тут нету смысла
/// </summary>
public class ParseServerGetData : MonoBehaviour
{
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();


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
        int id = GetUniqueId();

        CallbackRequestDataWrapperT<Task<ParseObject>> wrapperCallbackData =
            new CallbackRequestDataWrapperT<Task<ParseObject>>(id);
        _idCallback.Add(id);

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

                Debug.Log("P 600");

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
