using PVT.Core.Models;

namespace PVT.Core.Interfaces;

public interface IStationService
{
    IReadOnlyDictionary<Station, TestProgram> StationProgramMap { get; }
    IReadOnlyList<TestProgram> UnassignedPrograms { get; }
    IReadOnlyList<Station> Stations { get; }

    Task LoadStationsAsync();
    Task<bool> FillProgramToStationAsync(Station station, TestProgram program);
    Task<bool> ClearStationAsync(Station station);
    bool CanProgramFitStation(Station station, TestProgram program);
    TestProgram? GetProgramByStation(Station station);
    Station? GetStationByProgram(TestProgram program);
}
