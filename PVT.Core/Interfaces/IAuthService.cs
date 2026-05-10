using PVT.Core.Models;

namespace PVT.Core.Interfaces;

public interface IAuthService
{
    User? CurrentUser { get; }
    string? Token { get; }
    bool IsLoggedIn { get; }

    Task<bool> LoginAsync(string username, string password);
    Task<bool> LoginWithEngineerPasswordAsync(string password);
    void Logout();
    bool ValidateUserPermission(int requiredLevel);
}
