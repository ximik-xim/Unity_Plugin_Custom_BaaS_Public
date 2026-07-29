using UnityEngine;

/// <summary>
/// Автоматически открывает окно для подтверждения mail, если он не подтвержден
/// </summary>
public class AutoOpenPanelMailConfirmation : MonoBehaviour
{
    [SerializeField]
    private ControllerCheckMailConfirmation _autch;

    [SerializeField]
    private GameObject _panelMailConfirmation;

    private void Awake()
    {
        _autch.OnCompletedCheckMailConfirmation += OnCompletedCheckMailConfirmation;
    }

    private void OnCompletedCheckMailConfirmation()
    {
        if (_autch.CallBackServer == StatusCallBackServer.Ok)
        {
            //если у пользователя не подтвержден маил, то автоматически 
            if (_autch.UserIsCheckMailConfirmation.IsContinue == false) 
            {
                _panelMailConfirmation.SetActive(true);
            }
        }
    }

    private void OnDestroy()
    {
        _autch.OnCompletedCheckMailConfirmation -= OnCompletedCheckMailConfirmation;
    }
}
