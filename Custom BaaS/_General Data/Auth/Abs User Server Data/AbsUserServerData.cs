using System;
using UnityEngine;

public abstract class AbsUserServerData : MonoBehaviour
{
   public abstract bool UserIsAuth();
   
   public abstract string GetUserId();
   
   public abstract string GetMail();
   
   public abstract string GetPhoneNumber();

   public abstract event Action OnSignOut;
   public abstract void SignOut();
}
