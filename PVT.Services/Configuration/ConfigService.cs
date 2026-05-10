using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Extensions.Logging;
using PVT.Core.Interfaces;

namespace PVT.Services.Configuration;

public class ConfigService : IConfigService
{
    private readonly ILogger<ConfigService> _logger;

    public string PTSURL { get; set; } = "http://10.164.1.3";
    public string MESURL { get; set; } = "http://10.164.1.3";
    public string PTSURL_Thailand { get; set; } = "http://10.21.220.5";
    public string MESURL_Thailand { get; set; } = "http://10.21.220.2";
    public string Culture { get; set; } = "zh";
    public string ConnectString { get; set; } = string.Empty;
    public string LocalProgramPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LocalProgram");
    public string LocalProjectPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LocalProject", "ProjectConfig");
    public string StationTemplatePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LocalProject", "StationTemplate");
    public string UserLoginMsgPath => @"C:\ProgramData\SoftwareResource\UserMessage";
    public string VersionConfigPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VersionRecord");
    public string TmsConfigPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "IniConfig", "TmsDataExchangeConfig.ini");

    public ConfigService(ILogger<ConfigService> logger)
    {
        _logger = logger;
        LoadFromIni();
    }

    private void LoadFromIni()
    {
        try
        {
            var country = ReadIniValue(TmsConfigPath, "StationConfig", "Country");
            if (!string.IsNullOrEmpty(country) && country.ToLower().Contains("thailand"))
            {
                PTSURL = PTSURL_Thailand;
                MESURL = MESURL_Thailand;
                Culture = "en";
            }
            else if (!string.IsNullOrEmpty(country) && country.ToLower().Contains("india"))
            {
                Culture = "en";
            }
            _logger.LogInformation("Config loaded. PTSURL={PTSURL}, Culture={Culture}", PTSURL, Culture);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load INI config");
        }
    }

    public T? GetConfigValue<T>(string section, string key) where T : class
    {
        var value = ReadIniValue(TmsConfigPath, section, key);
        if (string.IsNullOrEmpty(value)) return null;
        return value as T;
    }

    public void SetConfigValue(string section, string key, string value)
    {
        WriteIniValue(TmsConfigPath, section, key, value);
    }

    public string ReadIniValue(string filePath, string section, string key)
    {
        if (!File.Exists(filePath)) return string.Empty;
        var sb = new StringBuilder(1024);
        GetPrivateProfileString(section, key, "", sb, 1024, filePath);
        return sb.ToString();
    }

    public void WriteIniValue(string filePath, string section, string key, string value)
    {
        WritePrivateProfileString(section, key, value, filePath);
    }

    [DllImport("kernel32.dll", EntryPoint = "GetPrivateProfileString")]
    private static extern uint GetPrivateProfileString(
        string sectionName, string keyName, string lpDefault,
        StringBuilder StringBuilder, uint nSize, string lpFileName);

    [DllImport("kernel32.dll", EntryPoint = "WritePrivateProfileString")]
    private static extern uint WritePrivateProfileString(
        string sectionName, string keyName, string value, string fileName);
}
