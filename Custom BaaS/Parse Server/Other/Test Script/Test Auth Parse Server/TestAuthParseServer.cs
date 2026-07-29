using System.Threading.Tasks;
using Parse;
using UnityEngine;

/// <summary>
/// Авторизация(чисто для тестов)
/// Пользователь должен быть создан на сервере Parse Server вручную
/// И иметь логин Admin@mail.ru, пароль Admin
/// </summary>
public class TestAuthParseServer : MonoBehaviour
{
    [SerializeField]
    private string _login = "Admin@mail.ru";

    [SerializeField]
    private string _password = "Admin";
    
    private void Start()
    {
        var callback= ParseClient.Instance.LogInAsync(_login, _password);
        callback.ContinueWith(Print);

        void Print(Task<ParseUser> obj)
        {
            if (callback.Result != null)
            {
                Debug.Log("Пользователь авторизован");
            }
            else
            {
                Debug.LogError(
                    "Не удалось авторизовать пользователя. Проверьте соединение и создана ли учетка на ParseServer");
            }
        }
    }
}
