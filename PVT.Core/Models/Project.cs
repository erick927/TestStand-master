using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PVT.Core.Models;

public partial class Project : ObservableObject
{
    [ObservableProperty]
    private string _title = "新建工程";

    [ObservableProperty]
    private ObservableCollection<Station> _stationList = new();
}
