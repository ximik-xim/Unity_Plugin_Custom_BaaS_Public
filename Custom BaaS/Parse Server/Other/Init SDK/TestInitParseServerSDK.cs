using System;
using System.IO;
using Parse;
using Parse.Infrastructure;
using UnityEngine;

public class TestInitParseServerSDK : MonoBehaviour
{
    [SerializeField]
    private string _appId = "MyUnityGameID";
    [SerializeField]
    private string _serverUrl = "http://192.168.1.105:1337/parse/";
    // Пусто, если на сервере отключен
    [SerializeField]
    private string _dotnetKey = "";
    
    private void Awake()
    {
        string appId = _appId;
        string serverUrl = _serverUrl;
        string dotnetKey = _dotnetKey; 
        
        new ParseClient(appId,serverUrl,dotnetKey,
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
        ).Publicize();
        
        Debug.Log($"[Parse] Успешно подключено к {serverUrl}");
    }
}
