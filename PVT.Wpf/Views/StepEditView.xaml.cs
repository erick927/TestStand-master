using System.Windows;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class StepEditView : Window
{
    public StepEditView(StepEditViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
