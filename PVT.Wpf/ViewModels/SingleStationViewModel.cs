using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PVT.Core.Interfaces;
using PVT.Core.Messages;
using PVT.Core.Models;

namespace PVT.Wpf.ViewModels;

public partial class SingleStationViewModel : ObservableObject, IRecipient<StationUpdateMessage>
{
    private readonly IStationService _stationService;
    private readonly ITestExecutionService _executionService;

    [ObservableProperty] private Station? _currentStation;
    [ObservableProperty] private TestProgram? _currentProgram;
    [ObservableProperty] private string _snInput = string.Empty;
    [ObservableProperty] private bool _isOnline = true;
    [ObservableProperty] private int _testProgress;
    [ObservableProperty] private string _statusText = "就绪";
    [ObservableProperty] private ObservableCollection<Result> _results = new();

    public SingleStationViewModel(IStationService stationService, ITestExecutionService executionService)
    {
        _stationService = stationService;
        _executionService = executionService;
        WeakReferenceMessenger.Default.Register(this);
    }

    public void Receive(StationUpdateMessage message) { /* Update station status */ }

    [RelayCommand]
    private void StartTest() { /* Trigger test via SN input */ }

    [RelayCommand]
    private void ToggleOnline() { IsOnline = !IsOnline; }

    [RelayCommand]
    private void CheckStation() { /* Station point check */ }
}
