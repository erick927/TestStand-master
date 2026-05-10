using System.Windows;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class ReTestReasonView : Window
{
    public ReTestReasonView(ReTestReasonViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
