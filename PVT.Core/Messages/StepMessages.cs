using CommunityToolkit.Mvvm.Messaging.Messages;
using PVT.Core.Models;

namespace PVT.Core.Messages;

public sealed class StepResultMessage : ValueChangedMessage<(int ProgramId, int StepIndex, Result Result)>
{
    public StepResultMessage((int, int, Result) value) : base(value) { }
}

public sealed class StepExecutingMessage : ValueChangedMessage<(int ProgramId, bool IsExecuting)>
{
    public StepExecutingMessage((int, bool) value) : base(value) { }
}

public sealed class ProgressUpdateMessage : ValueChangedMessage<(int ProgramId, int CurrentStep, int TotalSteps, int PassedSteps)>
{
    public ProgressUpdateMessage((int, int, int, int) value) : base(value) { }
}

public sealed class InterruptedPointMessage : ValueChangedMessage<(int ProgramId, int StepIndex)>
{
    public InterruptedPointMessage((int, int) value) : base(value) { }
}
