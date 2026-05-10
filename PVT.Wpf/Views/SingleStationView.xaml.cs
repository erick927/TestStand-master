using System.Windows.Controls;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class SingleStationView : UserControl
{
    public SingleStationView(SingleStationViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
