using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PVT.Core.Models;

namespace PVT.Wpf.ViewModels;

public partial class DeviceConfigViewModel : ObservableObject
{
    [ObservableProperty] private Device? _currentDevice;
    [ObservableProperty] private string _deviceName = string.Empty;
    [ObservableProperty] private int _communicationType;

    [RelayCommand]
    private void Save() { /* Save device config */ }

    [RelayCommand]
    private void Cancel() { /* Cancel editing */ }
}
