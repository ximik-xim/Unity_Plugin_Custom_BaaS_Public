using UnityEngine;

public class LogicPrintTextErrorPushMailConfirmation : MonoBehaviour
{
    [SerializeField]
    private ControllerPushMailConfirmation _autch;

    [SerializeField]
    private PrintTextError _printTextError;

    [SerializeField]
    private GameObject _panelError;
   
    private void Awake()
    {
        _autch.OnCompletedPushMailConfirmation += OnCompletedPushMailConfirmation;
    }

    private void OnCompletedPushMailConfirmation()
    {
        if (_autch.UserIsPushMailConfirmation.IsContinue == false)
        {
            _panelError.SetActive(true);
            _printTextError.PrintTextErrorAuth(_autch.UserIsPushMailConfirmation.TextError);
        }
        else
        {
            _printTextError.ClearText();
            _panelError.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        _autch.OnCompletedPushMailConfirmation -= OnCompletedPushMailConfirmation;
    }
}
