using System;
using Firebase.Auth;
using UnityEngine;

public class UserServerDataFirebase : AbsUserServerData
{
    public override bool UserIsAuth()
    {
        var auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
        // Если CurrentUser не null, значит пользователь авторизован
        return auth.CurrentUser != null;
    }

    public override string GetUserId()
    {
        return Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser.UserId;
    }

    public override string GetMail()
    {
        return Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser.Email;
    }

    public override string GetPhoneNumber()
    {
        return Firebase.Auth.FirebaseAuth.DefaultInstance.CurrentUser.PhoneNumber;
    }

    public override event Action OnSignOut;

    public override void SignOut()
    {
        FirebaseAuth.DefaultInstance.SignOut();
        OnSignOut?.Invoke();
    }
}
