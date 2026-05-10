using System.Windows;
using System.Windows.Controls;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        PasswordInput.PasswordChanged += OnPasswordChanged;
        Closed += (_, _) =>
        {
            if (!_viewModel.IsLoggedIn)
                Application.Current.Shutdown();
        };
    }

    private void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox pb)
            _viewModel.Password = pb.Password;
    }
}
