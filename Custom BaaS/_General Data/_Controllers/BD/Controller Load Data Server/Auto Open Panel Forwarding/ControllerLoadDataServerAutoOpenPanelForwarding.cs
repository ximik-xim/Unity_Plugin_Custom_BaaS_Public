using UnityEngine;

public class ControllerLoadDataServerAutoOpenPanelForwarding : MonoBehaviour
{
    [SerializeField]
    private ControllerLoadDataServer _controller;
    
    [SerializeField]
    private GameObject _panel;

    private void Awake()
    {
        _controller.OnCompletedLoadDataServer += OnCompletedLoadDataServer;
    }

    private void OnCompletedLoadDataServer()
    {
        if (_controller.UserIsLoadDataServer.IsContinue == false) 
        {
            _panel.SetActive(true);
        }
        else
        {
            _panel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        _controller.OnCompletedLoadDataServer -= OnCompletedLoadDataServer;
    }
}
