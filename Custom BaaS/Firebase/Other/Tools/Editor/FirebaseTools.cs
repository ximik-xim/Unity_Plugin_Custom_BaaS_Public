using Firebase.Auth;
using UnityEditor;
using UnityEngine;

public class FirebaseTools : MonoBehaviour
{
    [MenuItem("Tools/Firebase/Выйти из пользователя")]
    public static void SignOut()
    {
        if (FirebaseAuth.DefaultInstance != null)
        {
            FirebaseAuth.DefaultInstance.SignOut();
            Debug.Log("Firebase: Выход из аккаунта выполнен успешно.");
        }
    }
}
