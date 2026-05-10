using System.Windows.Controls;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class StationConfigView : UserControl
{
    public StationConfigView(StationConfigViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
