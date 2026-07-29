using UnityEngine;

/// <summary>
/// Будет отвечать за вывод ошибок при авторизации
/// </summary>
public class LogicPrintTextErrorLoginUser : MonoBehaviour
{
    [SerializeField]
    private ControllerLoginUser _autch;

    [SerializeField]
    private PrintTextError _printTextError;

    [SerializeField]
    private GameObject _panelError;
   
    private void Awake()
    {
        _autch.OnCompletedLoginUser += OnLoginUser;
    }

    private void OnLoginUser()
    {
        if (_autch.UserIsLogin.IsContinue == false)
        {
            _panelError.SetActive(true);
            _printTextError.PrintTextErrorAuth(_autch.UserIsLogin.TextError);
        }
        else
        {
            _printTextError.ClearText();
            _panelError.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        _autch.OnCompletedLoginUser -= OnLoginUser;
    }
}
