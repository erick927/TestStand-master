using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PVT.Core.Interfaces;
using PVT.Core.Messages;
using PVT.Core.Models;

namespace PVT.Wpf.ViewModels;

public partial class ProgramEditorViewModel : ObservableObject
{
    private readonly ITestExecutionService _executionService;
    private readonly IProgramPersistenceService _persistenceService;
    private readonly IStationService _stationService;

    [ObservableProperty] private TestProgram? _program;
    [ObservableProperty] private ObservableCollection<Step> _stepList = new();
    [ObservableProperty] private ObservableCollection<Result> _resultList = new();
    [ObservableProperty] private Step? _selectedStep;
    [ObservableProperty] private string _prgTitle = string.Empty;
    [ObservableProperty] private string _stationLabel = "未使用工位";
    [ObservableProperty] private bool _isFilledInStation;
    [ObservableProperty] private bool _isRunning;
    [ObservableProperty] private bool _isPaused;
    [ObservableProperty] private int _currentStepIndex;
    [ObservableProperty] private int _totalSteps;
    [ObservableProperty] private int _progressValue;
    [ObservableProperty] private string _statusText = "就绪";

    public ProgramEditorViewModel(ITestExecutionService executionService,
        IProgramPersistenceService persistenceService, IStationService stationService)
    {
        _executionService = executionService;
        _persistenceService = persistenceService;
        _stationService = stationService;
    }

    [RelayCommand]
    private async Task LoadProgramAsync(string filePath)
    {
        var program = await _persistenceService.LoadFromXmlAsync(filePath);
        if (program != null) SetProgram(program);
    }

    [RelayCommand]
    private async Task SaveProgramAsync()
    {
        if (Program != null) await _persistenceService.SaveToXmlAsync(Program);
    }

    [RelayCommand]
    private async Task RunAsync()
    {
        if (Program == null) return;
        IsRunning = true;
        StatusText = "测试中...";
        await _executionService.ExecuteAsync(Program);
        IsRunning = false;
        StatusText = "就绪";
    }

    [RelayCommand]
    private async Task SingleStepAsync()
    {
        if (Program != null) await _executionService.SingleStepAsync(Program);
    }

    [RelayCommand]
    private void Pause()
    {
        if (Program == null) return;
        _executionService.Pause(Program);
        IsPaused = !IsPaused;
        StatusText = IsPaused ? "已暂停" : "测试中...";
    }

    [RelayCommand]
    private void Stop()
    {
        if (Program == null) return;
        _executionService.Stop(Program);
        IsRunning = false;
        IsPaused = false;
        StatusText = "已停止";
    }

    [RelayCommand]
    private void FillInStation() { /* Coordinate with StationService */ }

    [RelayCommand]
    private void DetachFromStation() { /* Detach from station */ }

    [RelayCommand]
    private void AddStep() { /* Add new step */ }
    [RelayCommand]
    private void DeleteStep() { /* Delete selected step */ }
    [RelayCommand]
    private void EditStep() { /* Open step editor */ }

    private void SetProgram(TestProgram program)
    {
        Program = program;
        PrgTitle = program.Title;
        StepList = program.StepList;
        TotalSteps = program.StepList.Count;
        _executionService.RegisterProgram(program);
    }
}
