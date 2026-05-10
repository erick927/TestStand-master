using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Wpf.Services.Placeholders;

public class TestExecutionServicePlaceholder : ITestExecutionService
{
    public Task<bool> ExecuteAsync(TestProgram program, int startIndex = 0, bool singleStep = false,
        CancellationToken cancellationToken = default) => Task.FromResult(true);

    public Task<bool> SingleStepAsync(TestProgram program) => Task.FromResult(true);
    public void Pause(TestProgram program) { }
    public void Stop(TestProgram program) { }
    public bool IsExecuting(TestProgram program) => false;
    public TestProgram? GetProgramById(int id) => null;
    public void RegisterProgram(TestProgram program) { }
    public void UnregisterProgram(TestProgram program) { }
}
