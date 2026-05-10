using System.Windows.Controls;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class ProgramEditorView : UserControl
{
    public ProgramEditorView(ProgramEditorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
