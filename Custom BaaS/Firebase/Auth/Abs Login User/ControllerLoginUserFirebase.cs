using System;
using System.Collections.Generic;
using Firebase;
using UnityEngine;
using Random = UnityEngine.Random;


/// <summary>
/// Авторизация пользователя через Firebase
/// </summary>
public class ControllerLoginUserFirebase : AbsControllerLoginUser
{
   [SerializeField]
   private LoginUserFirebaseAuth _loginUserFirebaseAuth;

   /// <summary>
   /// Список Id callback, которые сейчас в ожидании
   /// (сериализован просто для удобного отслеживания в инспекторе)
   /// </summary>
   [SerializeField]
   private List<int> _idCallback = new List<int>();
   
   public override GetServerRequestData<DataIsContinue> LoginUser(string email, string password)
   {
        int id = GetUniqueId();
       
       CallbackRequestDataWrapperT<DataIsContinue> wrapperCallbackData = new CallbackRequestDataWrapperT<DataIsContinue>(id);
       
       var callback = _loginUserFirebaseAuth.LoginUser(email, password);

       if (callback.IsGetDataCompleted == false)
       {
           callback.OnGetDataCompleted += OnCheckLoginUser;
       }
       else
       {
           CheckLoginUser();
       }

       void OnCheckLoginUser()
       {
           callback.OnGetDataCompleted -= OnCheckLoginUser;
           CheckLoginUser();
       }

       void CheckLoginUser()
       {
           if (callback.GetData.IsCanceled == true)
           {
               string textError = "Авторизация пользователя было отменено.";

               wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
               wrapperCallbackData.Data.GetData = new DataIsContinue(false, textError);

               wrapperCallbackData.Data.IsGetDataCompleted = true;
               wrapperCallbackData.Data.Invoke();
               

               return;
           }

           if (callback.GetData.IsFaulted == true)
           {
               var firebaseEx = callback.GetData.Exception.InnerException as FirebaseException;

               if (firebaseEx != null)
               {
                   wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                   wrapperCallbackData.Data.GetData = new DataIsContinue(false, RussianTextErrorFirebaseException.GetRussianError(firebaseEx));

                   wrapperCallbackData.Data.IsGetDataCompleted = true;
                   wrapperCallbackData.Data.Invoke();
               }
               else
               {
                   wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Error;
                   wrapperCallbackData.Data.GetData = new DataIsContinue(false, "Произошла ошибка при авторизации, попробуйте позже");

                   wrapperCallbackData.Data.IsGetDataCompleted = true;
                   wrapperCallbackData.Data.Invoke();
               }
               return;
           }

           if (callback.GetData.IsCompleted == true)
           {
               Debug.Log("Пользователь Firebase успешно авторизирован");
               
               wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
               wrapperCallbackData.Data.GetData = new DataIsContinue(true);

               wrapperCallbackData.Data.IsGetDataCompleted = true;
               wrapperCallbackData.Data.Invoke();
           }
       }
       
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
