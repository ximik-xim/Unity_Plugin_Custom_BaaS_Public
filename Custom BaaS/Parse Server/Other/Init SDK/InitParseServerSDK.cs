using System;
using System.IO;
using Parse;
using Parse.Infrastructure;
using UnityEngine;

public class InitParseServerSDK : MonoBehaviour
{
    [SerializeField]
    private string _appId = "MyUnityGameID";
    [SerializeField]
    private string _serverUrl = "http://192.168.1.105:1337/parse/";
    // Пусто, если на сервере отключен
    [SerializeField]
    private string _dotnetKey = "";
    
    [SerializeField]
    private bool _isInitAwake;    
    
    private void Awake()
    {
        if (_isInitAwake ==true)
        {
            InitSDK();
        }
   
    }
    
    /// <summary>
    /// В Parse SDK инициализация != то что соединились с сервером и проверили соединение
    /// </summary>
    public void InitSDK()
    {
        var client = new ParseClient(_appId, _serverUrl, _dotnetKey,
            new LateInitializedMutableServiceHub { },
            new MetadataMutator
            {
                EnvironmentData = new EnvironmentData { OSVersion = SystemInfo.operatingSystem, Platform = $"Unity {Application.unityVersion} on {SystemInfo.operatingSystemFamily}", 
                    TimeZone = TimeZoneInfo.Local.StandardName },
                HostManifestData = new HostManifestData { Name = Application.productName, Identifier = Application.productName, ShortVersion = Application.version, Version = Application.version }
            },
            new AbsoluteCacheLocationMutator
            {
                CustomAbsoluteCacheFilePath = $"{Application.persistentDataPath.Replace('/', Path.DirectorySeparatorChar)}{Path.DirectorySeparatorChar}Parse.cache"
            }
        );
        
        // Регистрируем клиент глобально
        client.Publicize(); 
    }
}
