using CommunityToolkit.Mvvm.ComponentModel;
using PVT.Core.Enums;

namespace PVT.Core.Models;

public partial class User : ObservableObject
{
    [ObservableProperty]
    private string _userName = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private int _userLevel;

    [ObservableProperty]
    private string _createTime = string.Empty;
}
