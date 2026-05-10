using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Wpf.Services.Placeholders;

public class StationServicePlaceholder : IStationService
{
    public IReadOnlyDictionary<Station, TestProgram> StationProgramMap { get; } =
        new Dictionary<Station, TestProgram>();
    public IReadOnlyList<TestProgram> UnassignedPrograms { get; } = new List<TestProgram>();
    public IReadOnlyList<Station> Stations { get; } = new List<Station>();

    public Task LoadStationsAsync() => Task.CompletedTask;
    public Task<bool> FillProgramToStationAsync(Station station, TestProgram program) =>
        Task.FromResult(true);
    public Task<bool> ClearStationAsync(Station station) => Task.FromResult(true);
    public bool CanProgramFitStation(Station station, TestProgram program) => true;
    public TestProgram? GetProgramByStation(Station station) => null;
    public Station? GetStationByProgram(TestProgram program) => null;
}
