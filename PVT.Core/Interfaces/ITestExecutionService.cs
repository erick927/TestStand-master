using PVT.Core.Models;

namespace PVT.Core.Interfaces;

public interface ITestExecutionService
{
    Task<bool> ExecuteAsync(TestProgram program, int startIndex = 0, bool singleStep = false, CancellationToken cancellationToken = default);
    Task<bool> SingleStepAsync(TestProgram program);
    void Pause(TestProgram program);
    void Stop(TestProgram program);
    bool IsExecuting(TestProgram program);
    TestProgram? GetProgramById(int id);
    void RegisterProgram(TestProgram program);
    void UnregisterProgram(TestProgram program);
}
