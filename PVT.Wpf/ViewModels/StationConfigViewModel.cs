using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Wpf.ViewModels;

public partial class StationConfigViewModel : ObservableObject
{
    private readonly IStationService _stationService;
    private readonly IProgramPersistenceService _persistenceService;

    [ObservableProperty] private ObservableCollection<Station> _stations = new();
    [ObservableProperty] private Station? _selectedStation;
    [ObservableProperty] private ObservableCollection<Device> _deviceList = new();

    public StationConfigViewModel(IStationService stationService, IProgramPersistenceService persistenceService)
    {
        _stationService = stationService;
        _persistenceService = persistenceService;
    }

    [RelayCommand]
    private async Task LoadStationsAsync()
    {
        await _stationService.LoadStationsAsync();
        Stations = new ObservableCollection<Station>(_stationService.Stations);
    }

    [RelayCommand]
    private void AddStation() { Stations.Add(new Station()); }

    [RelayCommand]
    private void RemoveStation(Station station) { Stations.Remove(station); }

    [RelayCommand]
    private void AddDevice() { if (SelectedStation != null) SelectedStation.DeviceList.Add(new Device()); }

    [RelayCommand]
    private void RemoveDevice(Device device) { SelectedStation?.DeviceList.Remove(device); }

    [RelayCommand]
    private async Task SaveAsync() { /* Save station config */ }
}
