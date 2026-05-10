using System.Windows.Controls;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class StationOverviewView : UserControl
{
    public StationOverviewView(StationOverviewViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
