using UnityEngine;

/// <summary>
/// В случае ошибки при попытки проверки уст ли данные пользователя, будет открывать окно с ошибкой
/// (по идеи в этом окне будет возможность заново сделать запрос на проверку)
/// </summary>
public class LogicPrintTextErrorLoadDataServer : MonoBehaviour
{
    [SerializeField]
    private ControllerLoadDataServer _controller;

    [SerializeField]
    private PrintTextError _printTextError;

    [SerializeField]
    private GameObject _panelError;

    private void Awake()
    {
        _controller.OnCompletedLoadDataServer += OnCompletedLoadDataServer;
    }

    private void OnCompletedLoadDataServer()
    {
        if (_controller.UserIsLoadDataServer.IsContinue == false) 
        {
            _panelError.SetActive(true);
            _printTextError.PrintTextErrorAuth(_controller.UserIsLoadDataServer.TextError);
        }
        else
        {
            _printTextError.ClearText();
            _panelError.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        _controller.OnCompletedLoadDataServer -= OnCompletedLoadDataServer;
    }
}
