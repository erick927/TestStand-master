using CommunityToolkit.Mvvm.ComponentModel;

namespace PVT.Wpf.ViewModels;

public partial class AboutViewModel : ObservableObject
{
    [ObservableProperty] private string _version = "3.0.0";
    [ObservableProperty] private string _copyright = "PVT Test Integration Platform";
}
