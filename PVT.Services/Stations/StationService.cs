using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using PVT.Core.Interfaces;
using PVT.Core.Models;
using PVT.Core.Messages;
using CommunityToolkit.Mvvm.Messaging;

namespace PVT.Services.Stations;

public class StationService : IStationService
{
    private readonly IProgramPersistenceService _persistenceService;
    private readonly IConfigService _configService;
    private readonly ILogger<StationService> _logger;

    private readonly ConcurrentDictionary<Station, TestProgram> _stationProgramMap = new();
    private readonly List<TestProgram> _unassignedPrograms = new();
    private readonly List<Station> _stations = new();

    public IReadOnlyDictionary<Station, TestProgram> StationProgramMap =>
        new Dictionary<Station, TestProgram>(_stationProgramMap);
    public IReadOnlyList<TestProgram> UnassignedPrograms => _unassignedPrograms.AsReadOnly();
    public IReadOnlyList<Station> Stations => _stations.AsReadOnly();

    public StationService(IProgramPersistenceService persistenceService,
        IConfigService configService, ILogger<StationService> logger)
    {
        _persistenceService = persistenceService;
        _configService = configService;
        _logger = logger;
    }

    public async Task LoadStationsAsync()
    {
        try
        {
            _stations.Clear();
            var projectPath = _configService.LocalProjectPath;
            var stationPath = System.IO.Path.Combine(projectPath, "StationConfig.xml");

            var project = await _persistenceService.LoadProjectAsync(stationPath);
            if (project?.StationList != null)
            {
                _stations.AddRange(project.StationList);
                _logger.LogInformation("Loaded {Count} stations", _stations.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load stations");
        }
    }

    public Task<bool> FillProgramToStationAsync(Station station, TestProgram program)
    {
        if (!station.CanProgramFitIn(program))
        {
            _logger.LogWarning("Program {Program} cannot fit station {Station}", program.Title, station.StationName);
            return Task.FromResult(false);
        }

        station.FillPrg = true;
        station.FitIn(program);
        _stationProgramMap[station] = program;
        _unassignedPrograms.Remove(program);

        WeakReferenceMessenger.Default.Send(new StationUpdateMessage(station));
        _logger.LogInformation("Program {Program} filled into station {Station}", program.Title, station.StationName);
        return Task.FromResult(true);
    }

    public Task<bool> ClearStationAsync(Station station)
    {
        if (_stationProgramMap.TryRemove(station, out var program))
        {
            program.StationName = "null";
            _unassignedPrograms.Add(program);
            station.FillPrg = false;

            WeakReferenceMessenger.Default.Send(new StationUpdateMessage(station));
            _logger.LogInformation("Station {Station} cleared", station.StationName);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public bool CanProgramFitStation(Station station, TestProgram program)
        => station.CanProgramFitIn(program);

    public TestProgram? GetProgramByStation(Station station)
    {
        _stationProgramMap.TryGetValue(station, out var program);
        return program;
    }

    public Station? GetStationByProgram(TestProgram program)
    {
        return _stationProgramMap.FirstOrDefault(x => x.Value == program).Key;
    }

    public void RegisterProgram(TestProgram program)
    {
        if (!_unassignedPrograms.Contains(program))
            _unassignedPrograms.Add(program);
    }

    public void UnregisterProgram(TestProgram program)
    {
        _unassignedPrograms.Remove(program);
        var station = GetStationByProgram(program);
        if (station != null)
            ClearStationAsync(station);
    }
}
