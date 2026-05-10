using System.Windows.Controls;
using PVT.Wpf.ViewModels;

namespace PVT.Wpf.Views;

public partial class AccountPermissionView : UserControl
{
    public AccountPermissionView(AccountPermissionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
