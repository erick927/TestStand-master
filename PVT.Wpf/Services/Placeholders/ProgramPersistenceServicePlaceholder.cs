using System.IO;
using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Wpf.Services.Placeholders;

public class ProgramPersistenceServicePlaceholder : IProgramPersistenceService
{
    public Task<TestProgram?> LoadFromXmlAsync(string filePath)
        => Task.FromResult<TestProgram?>(new TestProgram { Title = Path.GetFileNameWithoutExtension(filePath) });

    public Task<bool> SaveToXmlAsync(TestProgram program, string? filePath = null)
        => Task.FromResult(true);

    public Task<Project?> LoadProjectAsync(string filePath)
        => Task.FromResult<Project?>(new Project());

    public Task<bool> SaveProjectAsync(Project project, string? filePath = null)
        => Task.FromResult(true);

    public Task<Station?> LoadStationConfigAsync(string filePath)
        => Task.FromResult<Station?>(new Station());

    public Task<bool> SaveStationConfigAsync(Station station, string? filePath = null)
        => Task.FromResult(true);
}
