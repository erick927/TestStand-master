using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PVT.Core.Models;

public partial class TestProgram : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _sn = string.Empty;

    [ObservableProperty]
    private string _prgProcess = string.Empty;

    [ObservableProperty]
    private string _supportedMode = string.Empty;

    [ObservableProperty]
    private string _prgPath = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Device> _deviceList = new();

    [ObservableProperty]
    private ObservableCollection<Step> _stepList = new();

    [ObservableProperty]
    private Dictionary<string, Result> _resultDataPool = new();

    [ObservableProperty]
    private bool _isDebugFlag;

    [ObservableProperty]
    private bool _isFinnish;

    [ObservableProperty]
    private bool _handleStopFlag;

    [ObservableProperty]
    private Step? _currentStep;

    [ObservableProperty]
    private int _currentStepIndex;

    [ObservableProperty]
    private int _totalSteps;

    [ObservableProperty]
    private int _passedSteps;

    [ObservableProperty]
    private int _failedSteps;

    public string StationName { get; set; } = "null";
    public string StationCode { get; set; } = Guid.Empty.ToString();
    public bool DeviceChangeEnable { get; set; }
    public bool IsOutbound { get; set; }
    public bool TurnOff { get; set; }
    public int AlterStepIndex { get; set; } = -1;
}
