using CommunityToolkit.Mvvm.Messaging.Messages;

namespace PVT.Core.Messages;

public sealed class LoginSuccessMessage : ValueChangedMessage<string>
{
    public LoginSuccessMessage(string userName) : base(userName) { }
}

public sealed class ShowErrorMessage : ValueChangedMessage<(string Message, bool IsError)>
{
    public ShowErrorMessage((string, bool) value) : base(value) { }
}

public sealed class StartTestMessage : ValueChangedMessage<(string Sn, string Topic, bool IsGroup, Dictionary<string, string>? Params)>
{
    public StartTestMessage((string, string, bool, Dictionary<string, string>?) value) : base(value) { }
}

public sealed class SerialPortTimeoutMessage : ValueChangedMessage<(int ProgramId, ushort ComNum)>
{
    public SerialPortTimeoutMessage((int, ushort) value) : base(value) { }
}

public sealed class TurnOffPowerMessage : ValueChangedMessage<(int ProgramId, bool IsTurningOff)>
{
    public TurnOffPowerMessage((int, bool) value) : base(value) { }
}

public sealed class StatisticsUpdateMessage : ValueChangedMessage<bool>
{
    public StatisticsUpdateMessage() : base(true) { }
}

public sealed class ExtraParamMessage : ValueChangedMessage<(int ProgramId, string ParamName)>
{
    public ExtraParamMessage((int, string) value) : base(value) { }
}
