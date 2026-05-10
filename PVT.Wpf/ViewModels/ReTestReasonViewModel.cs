using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PVT.Wpf.ViewModels;

public partial class ReTestReasonViewModel : ObservableObject
{
    [ObservableProperty] private string _reason = string.Empty;
    [ObservableProperty] private string _sn = string.Empty;
    [ObservableProperty] private List<string> _commonReasons = ["功能复测", "外观检查", "性能验证", "客户要求"];

    [RelayCommand]
    private void Confirm() { /* Confirm re-test with reason */ }

    [RelayCommand]
    private void Cancel() { /* Cancel re-test */ }
}
