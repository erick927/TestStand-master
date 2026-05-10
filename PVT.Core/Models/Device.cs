using CommunityToolkit.Mvvm.ComponentModel;
using PVT.Core.Enums;

namespace PVT.Core.Models;

public partial class Device : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private DeviceCommunicationType _deviceCommunicationType = DeviceCommunicationType.Null;

    [ObservableProperty]
    private string _deviceComParam = string.Empty;

    [ObservableProperty]
    private string _portNum = string.Empty;

    [ObservableProperty]
    private byte _slaveAddress;

    public override string ToString() => Name;
}
