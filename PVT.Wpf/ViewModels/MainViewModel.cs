using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using PVT.Core.Interfaces;
using PVT.Wpf.Services;
using PVT.Wpf.Views;

namespace PVT.Wpf.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly IStationService _stationService;
    private readonly IThemeService _themeService;
    private readonly IConfigService _configService;
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty] private string _userName = string.Empty;
    [ObservableProperty] private int _totalTestCount;
    [ObservableProperty] private int _totalFailCount;
    [ObservableProperty] private double _passRate = 100;
    [ObservableProperty] private bool _isMqttConnected;
    [ObservableProperty] private string _currentPage = "工位总览";
    [ObservableProperty] private bool _isDarkTheme;
    [ObservableProperty] private object? _currentView;

    public MainViewModel(IAuthService authService, IStationService stationService,
        IThemeService themeService, IConfigService configService, IServiceProvider serviceProvider)
    {
        _authService = authService;
        _stationService = stationService;
        _themeService = themeService;
        _configService = configService;
        _serviceProvider = serviceProvider;
        UserName = _authService.CurrentUser?.UserName ?? "";

        NavigateTo("StationOverview");
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        _themeService.ToggleTheme();
        IsDarkTheme = _themeService.CurrentTheme == ThemeMode.Dark;
    }

    [RelayCommand]
    private void NavigateTo(string page)
    {
        CurrentPage = page switch
        {
            "StationOverview" => "工位总览",
            "ProgramDetail" => "程序管理",
            "StationConfig" => "工位配置",
            "AccountPermission" => "权限管理",
            "About" => "关于",
            _ => page
        };

        switch (page)
        {
            case "About":
                var aboutView = _serviceProvider.GetRequiredService<AboutView>();
                aboutView.ShowDialog();
                break;
            default:
                CurrentView = page switch
                {
                    "StationOverview" => _serviceProvider.GetRequiredService<StationOverviewView>(),
                    "ProgramDetail" => _serviceProvider.GetRequiredService<ProgramDetailView>(),
                    "StationConfig" => _serviceProvider.GetRequiredService<StationConfigView>(),
                    "AccountPermission" => _serviceProvider.GetRequiredService<AccountPermissionView>(),
                    _ => _serviceProvider.GetRequiredService<StationOverviewView>()
                };
                break;
        }
    }

    [RelayCommand]
    private void Logout()
    {
        _authService.Logout();
        var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
        loginWindow.Show();

        if (App.Current.Windows.Count > 0)
            App.Current.Windows[^1].Close(); // close current main window
    }
}
