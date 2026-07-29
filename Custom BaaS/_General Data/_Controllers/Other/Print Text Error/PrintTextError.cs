using Firebase;
using Firebase.Auth;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Будет отвечать за вывод сообщений об ошибке
/// </summary>
public class PrintTextError : MonoBehaviour
{
    [SerializeField]
    private Text _text;
    
    public void PrintTextErrorAuth(string text = "Произошла непредвиденная ошибка, повторите попытку позже")
    {
        _text.text = text;
        Debug.Log(text);
    }

    public void ClearText()
    {
        _text.text = "";
    }

}
