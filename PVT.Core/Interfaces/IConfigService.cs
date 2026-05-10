namespace PVT.Core.Interfaces;

public interface IConfigService
{
    string PTSURL { get; set; }
    string MESURL { get; set; }
    string Culture { get; set; }
    string ConnectString { get; set; }
    string LocalProgramPath { get; }
    string LocalProjectPath { get; }
    string UserLoginMsgPath { get; }

    T? GetConfigValue<T>(string section, string key) where T : class;
    void SetConfigValue(string section, string key, string value);
    string ReadIniValue(string filePath, string section, string key);
}
