using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Wpf.Services.Placeholders;

public class AuthServicePlaceholder : IAuthService
{
    public User? CurrentUser { get; private set; }
    public string? Token { get; private set; }
    public bool IsLoggedIn { get; private set; }

    public Task<bool> LoginAsync(string username, string password)
    {
        // Placeholder - will be fully implemented in Phase 2
        CurrentUser = new User { UserName = username };
        IsLoggedIn = true;
        return Task.FromResult(true);
    }

    public Task<bool> LoginWithEngineerPasswordAsync(string password)
    {
        // Placeholder
        return Task.FromResult(true);
    }

    public void Logout()
    {
        CurrentUser = null;
        Token = null;
        IsLoggedIn = false;
    }

    public bool ValidateUserPermission(int requiredLevel)
        => CurrentUser?.UserLevel <= requiredLevel;
}
