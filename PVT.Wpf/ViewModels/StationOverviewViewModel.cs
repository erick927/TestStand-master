using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PVT.Core.Interfaces;
using PVT.Core.Messages;
using PVT.Core.Models;

namespace PVT.Wpf.ViewModels;

public partial class StationOverviewViewModel : ObservableObject
{
    private readonly IStationService _stationService;

    [ObservableProperty] private ObservableCollection<Station> _stations = new();

    public StationOverviewViewModel(IStationService stationService)
    {
        _stationService = stationService;
    }

    [RelayCommand]
    private async Task LoadStationsAsync()
    {
        await _stationService.LoadStationsAsync();
        Stations = new ObservableCollection<Station>(_stationService.Stations);
    }

    [RelayCommand]
    private async Task FillProgramAsync(Station station)
    {
        // Will use Messenger to coordinate with ProgramDetailViewModel
    }

    [RelayCommand]
    private async Task ClearStationAsync(Station station)
    {
        await _stationService.ClearStationAsync(station);
        WeakReferenceMessenger.Default.Send(new StationUpdateMessage(station));
    }
}
