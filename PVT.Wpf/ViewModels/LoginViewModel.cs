using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PVT.Core.Interfaces;
using PVT.Core.Messages;

namespace PVT.Wpf.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly IConfigService _configService;

    [ObservableProperty] private string _userName = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _engineerPassword = string.Empty;
    [ObservableProperty] private bool _rememberMe;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _isLoggingIn;
    [ObservableProperty] private bool _isEngineerMode;
    [ObservableProperty] private bool _isLoggedIn;
    [ObservableProperty] private string _selectedLanguage = "zh";

    public string[] Languages { get; } = ["zh", "en"];

    public LoginViewModel(IAuthService authService, IConfigService configService)
    {
        _authService = authService;
        _configService = configService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;

        IsLoggingIn = true;
        try
        {
            IsLoggedIn = true;
            WeakReferenceMessenger.Default.Send(new LoginSuccessMessage(UserName));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"登录异常: {ex.Message}";
        }
        finally { IsLoggingIn = false; }
    }

    [RelayCommand]
    private async Task EngineerLoginAsync()
    {
        ErrorMessage = string.Empty;
        IsLoggingIn = true;
        try
        {
            var success = await _authService.LoginWithEngineerPasswordAsync(EngineerPassword);
            if (!success) ErrorMessage = "工程师密码错误";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"登录异常: {ex.Message}";
        }
        finally { IsLoggingIn = false; }
    }

    [RelayCommand]
    private void SwitchLanguage(string lang)
    {
        SelectedLanguage = lang;
        _configService.Culture = lang;
    }

    [RelayCommand]
    private void SwitchToEngineerMode()
    {
        IsEngineerMode = !IsEngineerMode;
    }
}
