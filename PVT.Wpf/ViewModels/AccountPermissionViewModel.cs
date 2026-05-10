using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Wpf.ViewModels;

public partial class AccountPermissionViewModel : ObservableObject
{
    private readonly IAuthService _authService;

    [ObservableProperty] private ObservableCollection<User> _users = new();
    [ObservableProperty] private User? _selectedUser;
    [ObservableProperty] private string _newUsername = string.Empty;
    [ObservableProperty] private string _newPassword = string.Empty;
    [ObservableProperty] private int _newUserLevel = 2;

    public AccountPermissionViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private void AddUser() { /* Add user */ }

    [RelayCommand]
    private void DeleteUser(User user) { /* Delete user */ }

    [RelayCommand]
    private void SaveChanges() { /* Save changes */ }
}
