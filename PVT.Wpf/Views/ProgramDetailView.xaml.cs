using System.Windows.Controls;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class ProgramDetailView : UserControl
{
    public ProgramDetailView(ProgramDetailViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
