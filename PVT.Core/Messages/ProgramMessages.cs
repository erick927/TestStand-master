using CommunityToolkit.Mvvm.Messaging.Messages;
using PVT.Core.Models;

namespace PVT.Core.Messages;

public sealed class ProgramExecutedMessage : ValueChangedMessage<(int ProgramId, int TotalSteps, bool IsPass)>
{
    public ProgramExecutedMessage((int, int, bool) value) : base(value) { }
}

public sealed class ProgramOpenedMessage : ValueChangedMessage<(TestProgram Program, Station? Station, bool IsNew)>
{
    public ProgramOpenedMessage((TestProgram, Station?, bool) value) : base(value) { }
}

public sealed class ProgramClosedMessage : ValueChangedMessage<TestProgram>
{
    public ProgramClosedMessage(TestProgram value) : base(value) { }
}

public sealed class ProgramStatusChangedMessage : ValueChangedMessage<(int ProgramId, int Status)>
{
    public ProgramStatusChangedMessage((int, int) value) : base(value) { }
}
