using System.Windows;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PVT.Core.Interfaces;
using PVT.Core.Messages;
using PVT.Wpf.Services;
using PVT.Wpf.ViewModels;
using PVT.Wpf.Views;

namespace PVT.Wpf;

public partial class App : Application
{
    private readonly IServiceProvider _services;
    private LoginWindow? _loginWindow;
    private MainWindow? _mainWindow;

    public static new App Current => (App)Application.Current;
    public IServiceProvider Services => _services;

    public App()
    {
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        _services = serviceCollection.BuildServiceProvider();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.AddDebug();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<INavigationService, NavigationService>();

        services.AddSingleton<IConfigService, PVT.Services.Configuration.ConfigService>();
        services.AddSingleton<IProgramPersistenceService, PVT.Services.DataAccess.ProgramXmlRepository>();
        services.AddSingleton<IDeviceService, PVT.Services.Communication.DeviceService>();
        services.AddSingleton<IAuthService, PVT.Services.Auth.AuthService>();
        services.AddSingleton<IStationService, PVT.Services.Stations.StationService>();
        services.AddSingleton<ITestExecutionService, PVT.Services.Execution.TestExecutionEngine>();

        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<StationOverviewViewModel>();
        services.AddTransient<SingleStationViewModel>();
        services.AddTransient<ProgramDetailViewModel>();
        services.AddTransient<ProgramEditorViewModel>();
        services.AddTransient<StationConfigViewModel>();
        services.AddTransient<DeviceConfigViewModel>();
        services.AddTransient<StepEditViewModel>();
        services.AddTransient<AccountPermissionViewModel>();
        services.AddTransient<AboutViewModel>();
        services.AddTransient<ReTestReasonViewModel>();

        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();
        services.AddTransient<ProgramEditorView>();
        services.AddTransient<ProgramDetailView>();
        services.AddTransient<StationOverviewView>();
        services.AddTransient<SingleStationView>();
        services.AddTransient<StationConfigView>();
        services.AddTransient<AccountPermissionView>();
        services.AddTransient<StepEditView>();
        services.AddTransient<AboutView>();
        services.AddTransient<ReTestReasonView>();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            // Listen for login success
            WeakReferenceMessenger.Default.Register<LoginSuccessMessage>(this, (r, m) =>
            {
                Application.Current.Dispatcher.Invoke(() => OpenMainWindow());
            });

            var themeService = _services.GetRequiredService<IThemeService>();
            themeService.ApplyTheme(PVT.Wpf.Services.ThemeMode.Light);

            _loginWindow = _services.GetRequiredService<LoginWindow>();
            _loginWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"启动失败: {ex.Message}\n\n{ex.InnerException?.Message}",
                "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenMainWindow()
    {
        if (_mainWindow != null) return;

        _loginWindow?.Close();
        _mainWindow = _services.GetRequiredService<MainWindow>();
        _mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        WeakReferenceMessenger.Default.Unregister<LoginSuccessMessage>(this);
        (_services as IDisposable)?.Dispose();
        base.OnExit(e);
    }
}
