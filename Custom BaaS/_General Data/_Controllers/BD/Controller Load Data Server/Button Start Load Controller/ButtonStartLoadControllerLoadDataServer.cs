using System;
using UnityEngine;
using UnityEngine.UI;

public class ButtonStartLoadControllerLoadDataServer : MonoBehaviour
{
    [SerializeField]
    private ControllerLoadDataServer _controllerLoadDataServer;

    [SerializeField]
    private Button _button;

    private void Awake()
    {
        if (_controllerLoadDataServer.IsInit == false)
        {
            _controllerLoadDataServer.OnInit += OnInitСontrollerLoadDataServer;
        }
        else
        {
            Init();
        }
    }

    private void OnInitСontrollerLoadDataServer()
    {
        if (_controllerLoadDataServer.IsInit == true)
        {
            _controllerLoadDataServer.OnInit -= OnInitСontrollerLoadDataServer;
            Init();
        }
    }

    private void Init()
    {
        _button.onClick.AddListener(ButtonClick);
    }



    private void ButtonClick()
    {
        _controllerLoadDataServer.LoadDataServer();
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(ButtonClick);
    }
}
