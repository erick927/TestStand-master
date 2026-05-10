using CommunityToolkit.Mvvm.ComponentModel;
using PVT.Core.Enums;

namespace PVT.Core.Models;

public partial class Step : ObservableObject
{
    [ObservableProperty]
    private int _index;

    [ObservableProperty]
    private Device _device = new() { DeviceCommunicationType = DeviceCommunicationType.Null };

    [ObservableProperty]
    private string _note = string.Empty;

    [ObservableProperty]
    private bool _isInterrupted;

    [ObservableProperty]
    private bool _isExcuted = true;

    [ObservableProperty]
    private int _delayTime;

    [ObservableProperty]
    private Result _result = new() { IsSaved = false, IsDisplayed = false, IsPass = true };

    [ObservableProperty]
    private int _onPass;

    [ObservableProperty]
    private int _onFail;

    [ObservableProperty]
    private bool _checkResult = true;

    public NullStepType NullStep { get; set; } = new() { NullOperation = NullOperationEnum.Null };

    public SerialPortStepType? SerialPortStep { get; set; }
    public SocketStepType? SocketStep { get; set; }
    public ModbusStepType? ModbusStep { get; set; }
    public CANStepType? CANStep { get; set; }
    public CANalystStepType? CANalystServer { get; set; }

    public Step(int index)
    {
        Index = index;
    }

    public Step() { }
}

public class NullStepType
{
    public NullOperationEnum NullOperation { get; set; } = NullOperationEnum.Null;
    public string OperationParams { get; set; } = string.Empty;
    public string InsertCmd { get; set; } = string.Empty;
}

public class SerialPortStepType
{
    public string SendData { get; set; } = string.Empty;
    public string ExpectedResponse { get; set; } = string.Empty;
    public int TimeoutMs { get; set; } = 3000;
}

public class SocketStepType
{
    public string SendData { get; set; } = string.Empty;
    public string ExpectedResponse { get; set; } = string.Empty;
    public int TimeoutMs { get; set; } = 5000;
    public string Address { get; set; } = string.Empty;
}

public class ModbusStepType
{
    public string FunctionCode { get; set; } = string.Empty;
    public string CmdParam { get; set; } = string.Empty;
    public int TimeoutMs { get; set; } = 3000;
}

public class CANStepType
{
    public string CanId { get; set; } = string.Empty;
    public string SendData { get; set; } = string.Empty;
    public string ExpectedResponse { get; set; } = string.Empty;
    public int TimeoutMs { get; set; } = 3000;
}

public class CANalystStepType
{
    public string CanId { get; set; } = string.Empty;
    public string SendData { get; set; } = string.Empty;
    public string ExpectedResponse { get; set; } = string.Empty;
    public int TimeoutMs { get; set; } = 3000;
}
