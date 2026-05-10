using System.Windows;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Closed += (_, _) => Application.Current.Shutdown();
    }
}
