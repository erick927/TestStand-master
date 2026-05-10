using CommunityToolkit.Mvvm.Messaging.Messages;
using PVT.Core.Models;

namespace PVT.Core.Messages;

public sealed class StationFillRequestMessage : ValueChangedMessage<(Station Station, TestProgram Program, bool Force)>
{
    public StationFillRequestMessage((Station, TestProgram, bool) value) : base(value) { }
}

public sealed class StationClearRequestMessage : ValueChangedMessage<Station>
{
    public StationClearRequestMessage(Station value) : base(value) { }
}

public sealed class StationUpdateMessage : ValueChangedMessage<Station>
{
    public StationUpdateMessage(Station value) : base(value) { }
}

public sealed class StationCheckMessage : ValueChangedMessage<Station>
{
    public StationCheckMessage(Station value) : base(value) { }
}
