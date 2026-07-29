using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Extensions;
using Firebase.Firestore;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Устанавливает (и добавляет) данные в документ (как с перезаписью всех данных в документе, так и перезаписью только некоторых полей в указанном документе) 
/// (может сам автоматически создать документ по указ. пути и засунуть в него данные)
/// </summary>
public class FirestoreSetDataStorage : MonoBehaviour
{
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();

    /// <summary>
    /// Path - путь до документа где хранятся данные (пр user/data/age)
    /// Data - сами данные в виде ключ - значения (в object можно и string(JSON) и int и т.д засунуть)
    /// Firestore - это само хранилище, если не указано, то будет брать дефолтное из google-services.json
    /// Options - это инструкция, каким образом будут установленны данные
    /// - SetOptions.MergeAll - Слияние всех полей
    /// Если документа на сервере не было, он его создаст. Если документ был, Firestore аккуратно объединит (замержит) старые данные с новыми
    /// Если поле было на сервере, но его нет словаре  — поле на сервере останется нетронутым
    /// Если поле было на сервере, и оно есть в словаре — значение поля на сервере перезапишется на новое(отправленное)
    /// - SetOptions.Overwrite - (по умолчанию выбран он) Полная перезапись документа по указанному пути (полностью перезапишет данные в документе по указанному пути, на данные которые отправили)
    ///
    /// TimeoutSec - время через которое верну Error, если не прийдет ответ от сервера
    /// Если будет выставлен в 0, то значит отключит время ожидание
    /// </summary>
    /// <returns></returns>
    public GetServerRequestData<Task> SetDataStorage(string path, Dictionary<string, object> data, SetOptions options = null, FirebaseFirestore firestore = null, float timeoutSec = 10)
    {
        if (firestore == null)
        {
            firestore = FirebaseFirestore.DefaultInstance;
        }
        
        int id = GetUniqueId();

        CallbackRequestDataWrapperT<Task> wrapperCallbackData = new CallbackRequestDataWrapperT<Task>(id);
        _idCallback.Add(id);
        
        DocumentReference doc = firestore.Document(path);

        var firestoreTask = doc.SetAsync(data, options);
        
        if (timeoutSec > 0) 
        {
            // Запускаем задачу-таймер, которая завершится через timeoutMs
            Task delayTask = Task.Delay((int)(timeoutSec * 1000));

            Task.WhenAny(firestoreTask, delayTask).ContinueWithOnMainThread(completedTask =>
            {
                if (_idCallback.Contains(id) == false)
                {     
                    //Значит callback уже отработал
                    return;
                }
                
                if (completedTask.Result == firestoreTask && firestoreTask.IsCompleted == true && firestoreTask.Status == TaskStatus.RanToCompletion) 
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                    wrapperCallbackData.Data.GetData = firestoreTask;
                }
                else
                {
                    if (completedTask.Result == firestoreTask)
                    {
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = firestoreTask;
                    }
                    else
                    {
                        wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                        wrapperCallbackData.Data.GetData = Task.FromException(new Exception("Превышение времени ожидания ответа"));
                    }
                }

                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();

                _idCallback.Remove(wrapperCallbackData.DataGet.IdMassage);

            });
        }
        else
        {
            firestoreTask.ContinueWithOnMainThread(task =>  
            {
                if (task.IsCompleted == true && task.Status == TaskStatus.RanToCompletion) 
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
                }
                else
                {
                    wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                }
          
                wrapperCallbackData.Data.GetData = task;

                wrapperCallbackData.Data.IsGetDataCompleted = true;
                wrapperCallbackData.Data.Invoke();

                _idCallback.Remove(wrapperCallbackData.DataGet.IdMassage);
            });
        }
        
        wrapperCallbackData.Data.GetData = firestoreTask;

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
