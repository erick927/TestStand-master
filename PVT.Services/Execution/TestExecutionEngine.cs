using System.Collections.Concurrent;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using PVT.Core.Enums;
using PVT.Core.Interfaces;
using PVT.Core.Messages;
using PVT.Core.Models;

namespace PVT.Services.Execution;

public class TestExecutionEngine : ITestExecutionService
{
    private readonly IDeviceService _deviceService;
    private readonly ILogger<TestExecutionEngine> _logger;
    private readonly ConcurrentDictionary<int, CancellationTokenSource> _executionTokens = new();
    private readonly ConcurrentDictionary<int, TestProgram> _registeredPrograms = new();

    public TestExecutionEngine(IDeviceService deviceService, ILogger<TestExecutionEngine> logger)
    {
        _deviceService = deviceService;
        _logger = logger;
    }

    public async Task<bool> ExecuteAsync(TestProgram program, int startIndex = 0,
        bool singleStep = false, CancellationToken cancellationToken = default)
    {
        try
        {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _executionTokens[program.Id] = cts;

            program.HandleStopFlag = false;
            program.IsFinnish = false;

            WeakReferenceMessenger.Default.Send(
                new ProgramStatusChangedMessage((program.Id, (int)StepExecutionStatus.Testing)));

            var stepList = program.StepList;
            int currentIndex = startIndex;

            while (currentIndex < stepList.Count && !cts.Token.IsCancellationRequested)
            {
                var step = stepList[currentIndex];
                program.CurrentStep = step;
                program.CurrentStepIndex = currentIndex;

                if (!step.IsExcuted)
                {
                    currentIndex++;
                    continue;
                }

                // Delay before step
                if (step.DelayTime > 0)
                {
                    try { await Task.Delay(step.DelayTime, cts.Token); }
                    catch (OperationCanceledException) { break; }
                }

                // Execute the step
                var result = await ExecuteStepAsync(step, program, cts.Token);

                WeakReferenceMessenger.Default.Send(
                    new StepResultMessage((program.Id, step.Index, result)));
                WeakReferenceMessenger.Default.Send(
                    new ProgressUpdateMessage((program.Id, currentIndex + 1, stepList.Count,
                        program.PassedSteps)));

                if (!result.IsPass)
                {
                    program.FailedSteps++;
                    if (step.OnFail > 0)
                    {
                        currentIndex = step.OnFail - 1;
                        continue;
                    }
                }
                else
                {
                    program.PassedSteps++;
                }

                // Determine next step
                if (singleStep) break;

                if (step.OnPass > 0 && result.IsPass)
                    currentIndex = step.OnPass - 1;
                else
                    currentIndex++;
            }

            bool isPass = !program.HandleStopFlag && !cts.Token.IsCancellationRequested;
            program.IsFinnish = true;

            WeakReferenceMessenger.Default.Send(
                new ProgramExecutedMessage((program.Id, stepList.Count, isPass)));
            WeakReferenceMessenger.Default.Send(
                new ProgramStatusChangedMessage((program.Id,
                    isPass ? (int)StepExecutionStatus.Pass : (int)StepExecutionStatus.Fail)));

            return isPass;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Program {Id} execution cancelled", program.Id);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Program {Id} execution error", program.Id);
            WeakReferenceMessenger.Default.Send(
                new ShowErrorMessage(($"程序执行异常: {ex.Message}", true)));
            return false;
        }
        finally
        {
            _executionTokens.TryRemove(program.Id, out _);
        }
    }

    public async Task<bool> SingleStepAsync(TestProgram program)
    {
        return await ExecuteAsync(program, program.CurrentStepIndex, true);
    }

    public void Pause(TestProgram program)
    {
        if (_executionTokens.TryGetValue(program.Id, out var cts))
        {
            // Signal pause by cancelling current step
            program.HandleStopFlag = true;
            _logger.LogInformation("Program {Id} paused", program.Id);
        }
    }

    public void Stop(TestProgram program)
    {
        if (_executionTokens.TryGetValue(program.Id, out var cts))
        {
            cts.Cancel();
            program.HandleStopFlag = true;
            _logger.LogInformation("Program {Id} stopped", program.Id);
        }
    }

    public bool IsExecuting(TestProgram program)
        => _executionTokens.ContainsKey(program.Id);

    public TestProgram? GetProgramById(int id)
    {
        _registeredPrograms.TryGetValue(id, out var program);
        return program;
    }

    public void RegisterProgram(TestProgram program)
    {
        _registeredPrograms[program.Id] = program;
    }

    public void UnregisterProgram(TestProgram program)
    {
        _registeredPrograms.TryRemove(program.Id, out _);
        if (_executionTokens.TryRemove(program.Id, out var cts))
            cts.Cancel();
    }

    private async Task<Result> ExecuteStepAsync(Step step, TestProgram program,
        CancellationToken cancellationToken)
    {
        var result = new Result { IsPass = true };

        try
        {
            switch (step.Device.DeviceCommunicationType)
            {
                case DeviceCommunicationType.Null:
                    await ExecuteNullStepAsync(step, program, result, cancellationToken);
                    break;

                case DeviceCommunicationType.SerialPort:
                case DeviceCommunicationType.ModbusRTU:
                case DeviceCommunicationType.Socket:
                case DeviceCommunicationType.CAN:
                case DeviceCommunicationType.CANalystServer:
                    await ExecuteCommunicationStepAsync(step, program, result, cancellationToken);
                    break;

                default:
                    result.IsPass = true;
                    result.ResultData = "No operation";
                    break;
            }
        }
        catch (OperationCanceledException)
        {
            result.IsPass = false;
            result.ErrorMsg = "操作被取消";
        }
        catch (Exception ex)
        {
            result.IsPass = false;
            result.ErrorMsg = ex.Message;
            _logger.LogError(ex, "Step {Index} execution error", step.Index);
        }

        return result;
    }

    private Task ExecuteNullStepAsync(Step step, TestProgram program, Result result,
        CancellationToken cancellationToken)
    {
        var nullOp = step.NullStep?.NullOperation ?? NullOperationEnum.Null;

        switch (nullOp)
        {
            case NullOperationEnum.Null:
                result.ResultData = string.Empty;
                break;
            case NullOperationEnum.Delay:
                if (int.TryParse(step.NullStep?.InsertCmd, out int delayMs))
                    return Task.Delay(delayMs, cancellationToken);
                result.ResultData = "延迟完成";
                break;
            case NullOperationEnum.SaveParam:
                if (program.ResultDataPool.ContainsKey(step.Result.KeyName))
                    program.ResultDataPool[step.Result.KeyName] = result;
                else
                    program.ResultDataPool.Add(step.Result.KeyName, result);
                result.ResultData = step.NullStep?.InsertCmd ?? "";
                break;
            case NullOperationEnum.GetDateTimeNow:
                result.ResultData = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                break;
            case NullOperationEnum.GetStationCode:
                result.ResultData = program.StationCode;
                break;
            default:
                result.ResultData = $"NullOp:{nullOp}";
                break;
        }

        result.IsPass = true;
        return Task.CompletedTask;
    }

    private async Task ExecuteCommunicationStepAsync(Step step, TestProgram program,
        Result result, CancellationToken cancellationToken)
    {
        var device = step.Device;
        var timeout = step.DelayTime > 0 ? step.DelayTime : 3000;

        // Open device if needed
        var opened = await _deviceService.OpenDeviceAsync(device, program.Id);
        if (!opened)
        {
            result.IsPass = false;
            result.ErrorMsg = $"打开设备 {device.Name} 失败";
            return;
        }

        try
        {
            var cmdParam = step.NullStep?.InsertCmd ?? "";

            if (step.SerialPortStep != null)
            {
                cmdParam = step.SerialPortStep.SendData;
            }
            else if (step.ModbusStep != null)
            {
                cmdParam = step.ModbusStep.CmdParam;
            }
            else if (step.SocketStep != null)
            {
                cmdParam = step.SocketStep.SendData;
            }

            var (success, response) = await _deviceService.SendAndReceiveAsync(
                device, cmdParam, timeout);

            result.IsPass = success;
            result.ResultData = response;
            result.ErrorMsg = success ? "" : "设备通信失败";
        }
        finally
        {
            await _deviceService.CloseDeviceAsync(device, program.Id);
        }
    }
}
