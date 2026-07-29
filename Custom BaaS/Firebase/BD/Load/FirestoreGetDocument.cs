using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Extensions;
using Firebase.Firestore;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Нужен чтобы получить документ из хранилища Firestore.
/// В документе уже по принципу ключ - значение, хранятся данные
/// ! Важный момент, вложенные коллекции в документ, таким образом не получить. Нужно именно к этим коллекциям обращаться по полному пути !
/// </summary>
public class FirestoreGetDocument : MonoBehaviour
{
    /// <summary>
    /// Список Id callback, которые сейчас в ожидании
    /// (сериализован просто для удобного отслеживания в инспекторе)
    /// </summary>
    [SerializeField]
    private List<int> _idCallback = new List<int>();

    /// <summary>
    /// Path - путь до документа где хранятся данные (пр user/data/age)
    /// Firestore - это само хранилище, если не указано, то будет брать дефолтное из google-services.json
    /// Source source - режим получения данных
    /// - Source.Default - сначала пытается пойти в интернет и скачать самый свежий документ с сервера,
    /// Если интернет есть, он скачивает данные из облака, обновляет локальный кэш на устройстве и возвращает тебе актуальный документ
    /// Если интернета нет, Firestore не выдает ошибку! Он лезет в локальный кэш устройства, берет оттуда последнюю сохраненную копию этого документа и отдает её
    /// - Source.Server - Запрос идет строго на сервера Google,
    /// Если интернета нет, метод мгновенно упадет с ошибкой
    /// - Source.Cache - Только локальный кэш,
    /// Этот режим запрещает Firestore выходить в интернет. Он ищет документ исключительно во внутренней памяти телефона
    ///
    /// TimeoutSec - время через которое верну Error, если не прийдет ответ от сервера
    /// Если будет выставлен в 0, то значит отключит время ожидание
    /// </summary>
    /// <returns></returns>
    public GetServerRequestData<Task<DocumentSnapshot>> GetDocumentStorage(string path, FirebaseFirestore firestore = null, Source source = Source.Default, float timeoutSec = 10)
    {
        if (firestore == null)
        {
            firestore = FirebaseFirestore.DefaultInstance;
        }

        int id = GetUniqueId();
        
        CallbackRequestDataWrapperT<Task<DocumentSnapshot>> wrapperCallbackData = new CallbackRequestDataWrapperT< Task<DocumentSnapshot>>(id);
        _idCallback.Add(id);
        
        DocumentReference doc = firestore.Document(path);

        var firestoreTask = doc.GetSnapshotAsync(source);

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
                        wrapperCallbackData.Data.GetData = Task.FromException<DocumentSnapshot>(new Exception("Превышение времени ожидания ответа"));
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
