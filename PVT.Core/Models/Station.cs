using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PVT.Core.Models;

public partial class Station : ObservableObject
{
    [ObservableProperty]
    private int _index;

    [ObservableProperty]
    private string _id = string.Empty;

    [ObservableProperty]
    private bool _fillPrg;

    [ObservableProperty]
    private bool _onLineStatus = true;

    [ObservableProperty]
    private string _stationName = string.Empty;

    [ObservableProperty]
    private string _stationProcess = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Device> _deviceList = new();

    [ObservableProperty]
    private bool _isRelatedTms;

    [ObservableProperty]
    private bool _checkSwitch;

    [ObservableProperty]
    private string _checkSN = string.Empty;

    [ObservableProperty]
    private string _checkPrgRelatedPath = string.Empty;

    [ObservableProperty]
    private string _uid = string.Empty;

    public bool CanProgramFitIn(TestProgram program)
    {
        if (!StationProcess.Contains(program.PrgProcess))
            return false;

        foreach (var deviceInPrg in program.DeviceList)
        {
            if (deviceInPrg.DeviceCommunicationType == Enums.DeviceCommunicationType.Null)
                continue;

            bool found = DeviceList.Any(d =>
                d.Name == deviceInPrg.Name &&
                d.DeviceCommunicationType == deviceInPrg.DeviceCommunicationType);
            if (!found) return false;
        }
        return true;
    }

    public void FitIn(TestProgram program)
    {
        foreach (var deviceInPrg in program.DeviceList)
        {
            var match = DeviceList.FirstOrDefault(d =>
                d.Name == deviceInPrg.Name &&
                d.DeviceCommunicationType == deviceInPrg.DeviceCommunicationType);
            if (match != null)
            {
                deviceInPrg.DeviceComParam = match.DeviceComParam;
                deviceInPrg.SlaveAddress = match.SlaveAddress;
                deviceInPrg.PortNum = match.PortNum;
            }
        }
        if (string.IsNullOrEmpty(program.PrgProcess))
            program.PrgProcess = StationProcess;
    }
}
