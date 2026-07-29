using System;
using System.Threading.Tasks;
using Parse;
using UnityEngine;

public class UserServerParseServer : AbsUserServerData
{
    public override bool UserIsAuth()
    {
        ParseUser currentUser = ParseClient.Instance.GetCurrentUser();
        return currentUser != null;
    }

    public override string GetUserId()
    {
        ParseUser currentUser = ParseClient.Instance.GetCurrentUser();
        return currentUser.ObjectId;
    }

    public override string GetMail()
    {
        ParseUser currentUser = ParseClient.Instance.GetCurrentUser();
        return currentUser.Email;
    }

    public override string GetPhoneNumber()
    {
        ParseUser currentUser = ParseClient.Instance.GetCurrentUser();
        return currentUser.Get<string>("phone");
    }

    public override event Action OnSignOut;

    public override async void SignOut()
    {
        try
        {
            await ParseClient.Instance.LogOutAsync();
        }
        catch (System.Exception ex)
        {
            UnityEngine.Debug.LogError($"[Parse] Ошибка при выходе: {ex.Message}");
        }
        
        OnSignOut?.Invoke();
    }
}