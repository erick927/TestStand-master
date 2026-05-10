using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Wpf.Services.Placeholders;

public class DeviceServicePlaceholder : IDeviceService
{
    public Task<bool> OpenDeviceAsync(Device device, object? context = null, int baudRate = 0)
        => Task.FromResult(true);

    public Task<bool> CloseDeviceAsync(Device device, object? context = null)
        => Task.FromResult(true);

    public Task<(bool Success, string Response)> SendAsync(Device device, string data, int timeoutMs = 3000)
        => Task.FromResult((true, string.Empty));

    public Task<(bool Success, string Response)> ReceiveAsync(Device device, int timeoutMs = 3000)
        => Task.FromResult((true, string.Empty));

    public Task<(bool Success, string Response)> SendAndReceiveAsync(Device device, string data, int timeoutMs = 3000)
        => Task.FromResult((true, string.Empty));
}
