using System.Collections.ObjectModel;
using System.Xml.Linq;
using PVT.Core.Enums;
using PVT.Core.Interfaces;
using PVT.Core.Models;
using Microsoft.Extensions.Logging;

namespace PVT.Services.DataAccess;

public class ProgramXmlRepository : IProgramPersistenceService
{
    private readonly ILogger<ProgramXmlRepository> _logger;

    public ProgramXmlRepository(ILogger<ProgramXmlRepository> logger)
    {
        _logger = logger;
    }

    public Task<TestProgram?> LoadFromXmlAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Program file not found: {Path}", filePath);
                return Task.FromResult<TestProgram?>(null);
            }

            var root = XElement.Load(filePath);
            var name = Path.GetFileNameWithoutExtension(filePath);
            var prg = new TestProgram
            {
                Title = name,
                PrgPath = filePath,
                Id = Interlocked.Increment(ref _nextId)
            };

            // Parse Configuration
            var configNode = root.Element("Configuration");
            if (configNode != null)
            {
                prg.PrgProcess = configNode.Element("process")?.Attribute("value")?.Value ?? "";
                prg.SupportedMode = configNode.Element("fitMode")?.Attribute("value")?.Value ?? "";
            }

            // Parse DeviceList
            var deviceListNode = root.Element("DeviceList");
            if (deviceListNode != null)
            {
                foreach (var devElem in deviceListNode.Elements("device"))
                {
                    var dev = new Device
                    {
                        Name = devElem.Attribute("name")?.Value ?? "",
                        DeviceCommunicationType = Enum.TryParse<DeviceCommunicationType>(
                            devElem.Attribute("deviceCommunicationType")?.Value, out var dt) ? dt : DeviceCommunicationType.Null
                    };
                    prg.DeviceList.Add(dev);
                }
            }

            // Parse StepList
            var stepListNode = root.Element("StepList");
            if (stepListNode != null)
            {
                int count = 0;
                foreach (var stepElem in stepListNode.Elements("step"))
                {
                    var index = int.Parse(stepElem.Attribute("Index")?.Value ?? "0");
                    if (index != count + 1)
                    {
                        _logger.LogError("Step index mismatch at index {Index}", index);
                        return Task.FromResult<TestProgram?>(null);
                    }
                    count++;

                    var step = new Step(index)
                    {
                        Note = stepElem.Attribute("Note")?.Value ?? "",
                        IsExcuted = bool.Parse(stepElem.Attribute("IsExcuted")?.Value ?? "true"),
                        DelayTime = int.Parse(stepElem.Attribute("DelayTime")?.Value ?? "0"),
                        OnPass = int.Parse(stepElem.Attribute("OnPass")?.Value ?? "0"),
                        OnFail = int.Parse(stepElem.Attribute("OnFail")?.Value ?? "0"),
                        CheckResult = stepElem.Attribute("CheckResult") != null
                            ? bool.Parse(stepElem.Attribute("CheckResult")?.Value ?? "true")
                            : true
                    };

                    step.Result = new Result
                    {
                        PassCondition = stepElem.Attribute("PassCondition")?.Value ?? "",
                        IsSaved = bool.Parse(stepElem.Attribute("IsSaved")?.Value ?? "false"),
                        KeyName = stepElem.Attribute("KeyName")?.Value ?? "",
                        IsDisplayed = bool.Parse(stepElem.Attribute("IsDisplayed")?.Value ?? "false")
                    };

                    var deviceName = stepElem.Attribute("device")?.Value ?? "";
                    if (!string.IsNullOrEmpty(deviceName))
                    {
                        step.Device = prg.DeviceList.FirstOrDefault(d => d.Name == deviceName)
                            ?? new Device { Name = deviceName, DeviceCommunicationType = DeviceCommunicationType.Null };
                    }

                    // Parse operation type: "Null|Null", "ModbusRTU|0F", etc.
                    var opValue = stepElem.Attribute("operation")?.Value ?? "Null|Null";
                    var cmdParam = stepElem.Attribute("CmdParam")?.Value ?? "";
                    ParseOperation(step, opValue, cmdParam);

                    prg.StepList.Add(step);
                }
            }

            prg.TotalSteps = prg.StepList.Count;
            _logger.LogInformation("Loaded program {Title} with {Count} steps", prg.Title, prg.TotalSteps);
            return Task.FromResult<TestProgram?>(prg);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load program from {Path}", filePath);
            return Task.FromResult<TestProgram?>(null);
        }
    }

    public Task<bool> SaveToXmlAsync(TestProgram program, string? filePath = null)
    {
        try
        {
            var path = filePath ?? program.PrgPath;
            if (string.IsNullOrEmpty(path)) return Task.FromResult(false);

            var root = new XElement("Mapping");

            // Configuration
            var config = new XElement("Configuration");
            config.Add(new XElement("process", new XAttribute("value", program.PrgProcess)));
            config.Add(new XElement("fitMode", new XAttribute("value", program.SupportedMode)));
            root.Add(config);

            // DeviceList
            var deviceList = new XElement("DeviceList");
            foreach (var dev in program.DeviceList)
            {
                deviceList.Add(new XElement("device",
                    new XAttribute("name", dev.Name),
                    new XAttribute("deviceCommunicationType", dev.DeviceCommunicationType.ToString())));
            }
            root.Add(deviceList);

            // StepList
            var stepList = new XElement("StepList");
            foreach (var step in program.StepList)
            {
                stepList.Add(new XElement("step",
                    new XAttribute("Index", step.Index),
                    new XAttribute("device", step.Device?.Name ?? ""),
                    new XAttribute("Note", step.Note),
                    new XAttribute("IsExcuted", step.IsExcuted),
                    new XAttribute("DelayTime", step.DelayTime),
                    new XAttribute("operation", GetOperationString(step)),
                    new XAttribute("CmdParam", GetCmdParam(step)),
                    new XAttribute("IsSaved", step.Result?.IsSaved ?? false),
                    new XAttribute("KeyName", step.Result?.KeyName ?? ""),
                    new XAttribute("IsDisplayed", step.Result?.IsDisplayed ?? false),
                    new XAttribute("PassCondition", step.Result?.PassCondition ?? ""),
                    new XAttribute("OnPass", step.OnPass),
                    new XAttribute("OnFail", step.OnFail),
                    new XAttribute("CheckResult", step.CheckResult)));
            }
            root.Add(stepList);

            root.Save(path);
            _logger.LogInformation("Saved program {Title} to {Path}", program.Title, path);
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save program {Title}", program.Title);
            return Task.FromResult(false);
        }
    }

    public Task<Project?> LoadProjectAsync(string filePath) => Task.FromResult<Project?>(null);
    public Task<bool> SaveProjectAsync(Project project, string? filePath = null) => Task.FromResult(true);
    public Task<Station?> LoadStationConfigAsync(string filePath) => Task.FromResult<Station?>(null);
    public Task<bool> SaveStationConfigAsync(Station station, string? filePath = null) => Task.FromResult(true);

    private static int _nextId = 1000;

    private static void ParseOperation(Step step, string operation, string cmdParam)
    {
        var parts = operation.Split('|');
        if (parts.Length < 2) return;

        var category = parts[0];
        var subOp = parts[1];

        switch (category)
        {
            case "Null":
                step.NullStep = new NullStepType
                {
                    NullOperation = Enum.TryParse<NullOperationEnum>(subOp, out var nop) ? nop : NullOperationEnum.Null,
                    InsertCmd = cmdParam
                };
                break;
            case "SerialPort":
                step.SerialPortStep = new SerialPortStepType { SendData = cmdParam };
                break;
            case "Socket":
                step.SocketStep = new SocketStepType { SendData = cmdParam };
                break;
            case "ModbusRTU":
                step.ModbusStep = new ModbusStepType { FunctionCode = subOp, CmdParam = cmdParam };
                break;
            case "CAN":
                step.CANStep = new CANStepType { CanId = subOp, SendData = cmdParam };
                break;
            case "CANalystServer":
                step.CANalystServer = new CANalystStepType { CanId = subOp, SendData = cmdParam };
                break;
        }
    }

    private static string GetOperationString(Step step)
    {
        if (step.ModbusStep != null) return $"ModbusRTU|{step.ModbusStep.FunctionCode}";
        if (step.SerialPortStep != null) return $"SerialPort|NormalString";
        if (step.SocketStep != null) return $"Socket|NormalString";
        if (step.CANStep != null) return $"CAN|{step.CANStep.CanId}";
        if (step.CANalystServer != null) return $"CANalystServer|{step.CANalystServer.CanId}";
        return $"Null|{step.NullStep?.NullOperation.ToString() ?? "Null"}";
    }

    private static string GetCmdParam(Step step)
    {
        if (step.ModbusStep != null) return step.ModbusStep.CmdParam;
        if (step.SerialPortStep != null) return step.SerialPortStep.SendData;
        if (step.SocketStep != null) return step.SocketStep.SendData;
        if (step.CANStep != null) return step.CANStep.SendData;
        if (step.CANalystServer != null) return step.CANalystServer.SendData;
        return step.NullStep?.InsertCmd ?? "";
    }
}
