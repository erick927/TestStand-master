using System.IO;
using PVT.Core.Interfaces;

namespace PVT.Wpf.Services.Placeholders;

public class ConfigServicePlaceholder : IConfigService
{
    public string PTSURL { get; set; } = "http://localhost";
    public string MESURL { get; set; } = "http://localhost";
    public string Culture { get; set; } = "zh";
    public string ConnectString { get; set; } = string.Empty;
    public string LocalProgramPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LocalProgram");
    public string LocalProjectPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LocalProject", "ProjectConfig");
    public string UserLoginMsgPath => @"C:\ProgramData\SoftwareResource\UserMessage";

    public T? GetConfigValue<T>(string section, string key) where T : class => default;
    public void SetConfigValue(string section, string key, string value) { }
    public string ReadIniValue(string filePath, string section, string key) => string.Empty;
}
