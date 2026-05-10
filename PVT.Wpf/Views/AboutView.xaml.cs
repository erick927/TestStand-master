using System.Windows;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class AboutView : Window
{
    public AboutView(AboutViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
