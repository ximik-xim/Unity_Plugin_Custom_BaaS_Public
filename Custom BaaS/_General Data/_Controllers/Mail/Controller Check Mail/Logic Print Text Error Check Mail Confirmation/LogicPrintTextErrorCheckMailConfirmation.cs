using UnityEngine;

/// <summary>
/// В случае ошибки при попытки проверки подтвержден ли mail, будет открывать окно с ошибкой
/// (по идеи в этом окне будет возможность заново сделать запрос на проверку подтверждения mail)
/// </summary>
public class LogicPrintTextErrorCheckMailConfirmation : MonoBehaviour
{
    [SerializeField]
    private ControllerCheckMailConfirmation _autch;

    [SerializeField]
    private PrintTextError _printTextError;

    [SerializeField]
    private GameObject _panelError;

    private void Awake()
    {
        _autch.OnCompletedCheckMailConfirmation += OnCompletedCheckMailConfirmation;
    }

    private void OnCompletedCheckMailConfirmation()
    {
        if (_autch.CallBackServer != StatusCallBackServer.Ok) 
        {
            _panelError.SetActive(true);
            _printTextError.PrintTextErrorAuth(_autch.UserIsCheckMailConfirmation.TextError);
        }
        else
        {
            _printTextError.ClearText();
            _panelError.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        _autch.OnCompletedCheckMailConfirmation -= OnCompletedCheckMailConfirmation;
    }
}
