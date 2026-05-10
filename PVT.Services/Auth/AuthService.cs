using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IConfigService _configService;
    private readonly ILogger<AuthService> _logger;
    private readonly HttpClient _httpClient;

    public User? CurrentUser { get; private set; }
    public string? Token { get; private set; }
    public string? Usercode { get; private set; }
    public string? RealUserName { get; private set; }
    public bool IsLoggedIn => CurrentUser != null && !string.IsNullOrEmpty(Token);

    public AuthService(IConfigService configService, ILogger<AuthService> logger)
    {
        _configService = configService;
        _logger = logger;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        try
        {
            var loginUrl = $"{_configService.PTSURL}/pts/interface/sys/clientLogin";

            var loginMsg = new
            {
                loginType = "PVT",
                username,
                password
            };

            var response = await _httpClient.PostAsJsonAsync(loginUrl, loginMsg);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Login failed with status {Status}", response.StatusCode);
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            var code = result.GetProperty("code").GetInt32();
            var success = result.GetProperty("success").GetBoolean();

            if (code == 0 && success)
            {
                var resultObj = result.GetProperty("result").GetRawText();

                Token = ExtractJsonValue(resultObj, "token");
                Usercode = ExtractJsonValue(resultObj, "username");
                RealUserName = ExtractJsonValue(resultObj, "realname");

                CurrentUser = new User
                {
                    UserName = username,
                    UserLevel = 2 // Default operator level
                };

                _logger.LogInformation("User {User} logged in successfully", username);
                return true;
            }

            _logger.LogWarning("Login failed: {Message}", result.GetProperty("message").GetString());
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login exception for user {User}", username);
            return false;
        }
    }

    public Task<bool> LoginWithEngineerPasswordAsync(string password)
    {
        // Engineer login with hardcoded password check
        // Original code compared against a configured engineer password
        var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "IniConfig", "TmsDataExchangeConfig.ini");
        var engPwd = _configService.ReadIniValue(configPath, "StationConfig", "EngineerPassword");

        if (string.IsNullOrEmpty(engPwd) || password == engPwd)
        {
            CurrentUser = new User { UserName = "Engineer", UserLevel = 0 };
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public void Logout()
    {
        CurrentUser = null;
        Token = null;
        Usercode = null;
        RealUserName = null;
        _logger.LogInformation("User logged out");
    }

    public bool ValidateUserPermission(int requiredLevel)
        => CurrentUser != null && CurrentUser.UserLevel <= requiredLevel;

    private static string ExtractJsonValue(string json, string key)
    {
        var searchKey = $"\"{key}\": \"";
        var idx = json.IndexOf(searchKey);
        if (idx >= 0)
        {
            idx += searchKey.Length;
            var end = json.IndexOf("\"", idx);
            if (end > idx) return json.Substring(idx, end - idx);
        }
        return string.Empty;
    }
}
