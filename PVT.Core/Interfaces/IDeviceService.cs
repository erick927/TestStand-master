using PVT.Core.Models;

namespace PVT.Core.Interfaces;

public interface IDeviceService
{
    Task<bool> OpenDeviceAsync(Device device, object? context = null, int baudRate = 0);
    Task<bool> CloseDeviceAsync(Device device, object? context = null);
    Task<(bool Success, string Response)> SendAsync(Device device, string data, int timeoutMs = 3000);
    Task<(bool Success, string Response)> ReceiveAsync(Device device, int timeoutMs = 3000);
    Task<(bool Success, string Response)> SendAndReceiveAsync(Device device, string data, int timeoutMs = 3000);
}
