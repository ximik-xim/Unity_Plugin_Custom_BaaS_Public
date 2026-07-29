using Parse;
using UnityEditor;
using UnityEngine;

public class ParseServerTools : MonoBehaviour
{
    [MenuItem("Tools/ParseServer/Выйти из пользователя")]
    public static void SignOut()
    {
        try
        {
            ParseClient.Instance.LogOutAsync();
        }
        catch (System.Exception ex)
        {
            UnityEngine.Debug.LogError($"[Parse] Ошибка при выходе: {ex.Message}");
        }
    }
}
