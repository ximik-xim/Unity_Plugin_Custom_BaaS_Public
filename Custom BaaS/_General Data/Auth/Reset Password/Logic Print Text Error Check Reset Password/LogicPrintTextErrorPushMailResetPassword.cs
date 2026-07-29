using UnityEngine;

public class LogicPrintTextErrorPushMailResetPassword : MonoBehaviour
{
    [SerializeField]
    private ControllerPushMassageMailResetPassword _autch;

    [SerializeField]
    private PrintTextError _printTextError;

    [SerializeField]
    private GameObject _panelError;
   
    private void Awake()
    {
        _autch.OnCompletedPushMassageMailResetPassword += OnCompletedPushMassageMailResetPassword;
    }

    private void OnCompletedPushMassageMailResetPassword()
    {
        if (_autch.UserIsPushMassageMailResetPassword.IsContinue == false)
        {
            _panelError.SetActive(true);
            _printTextError.PrintTextErrorAuth(_autch.UserIsPushMassageMailResetPassword.TextError);
        }
        else
        {
            _printTextError.PrintTextErrorAuth("Письмо для сброса пароля было отправлено вам на почту");
            _panelError.SetActive(true);
        }
    }

    private void OnDestroy()
    {
        _autch.OnCompletedPushMassageMailResetPassword -= OnCompletedPushMassageMailResetPassword;
    }
}
