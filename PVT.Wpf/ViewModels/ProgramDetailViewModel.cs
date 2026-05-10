using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Wpf.ViewModels;

public partial class ProgramDetailViewModel : ObservableObject
{
    private readonly IProgramPersistenceService _persistenceService;
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty] private ObservableCollection<TestProgram> _openPrograms = new();
    [ObservableProperty] private TestProgram? _selectedProgram;

    public ProgramDetailViewModel(IProgramPersistenceService persistenceService, IServiceProvider serviceProvider)
    {
        _persistenceService = persistenceService;
        _serviceProvider = serviceProvider;
    }

    [RelayCommand]
    private async Task OpenProgramAsync()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "测试程序文件 (*.xml)|*.xml|所有文件 (*.*)|*.*",
            Title = "打开测试程序"
        };

        if (dialog.ShowDialog() == true)
        {
            var program = await _persistenceService.LoadFromXmlAsync(dialog.FileName);
            if (program != null)
                OpenPrograms.Add(program);
        }
    }

    [RelayCommand]
    private void CloseProgram(TestProgram program)
    {
        OpenPrograms.Remove(program);
    }
}
