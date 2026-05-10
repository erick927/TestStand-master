using PVT.Core.Models;

namespace PVT.Core.Interfaces;

public interface IProgramPersistenceService
{
    Task<TestProgram?> LoadFromXmlAsync(string filePath);
    Task<bool> SaveToXmlAsync(TestProgram program, string? filePath = null);
    Task<Project?> LoadProjectAsync(string filePath);
    Task<bool> SaveProjectAsync(Project project, string? filePath = null);
    Task<Station?> LoadStationConfigAsync(string filePath);
    Task<bool> SaveStationConfigAsync(Station station, string? filePath = null);
}
