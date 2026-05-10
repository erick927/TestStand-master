using System.Collections.Concurrent;
using System.IO.Ports;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using PVT.Core.Enums;
using PVT.Core.Interfaces;
using PVT.Core.Models;

namespace PVT.Services.Communication;

public class DeviceService : IDeviceService
{
    private readonly ILogger<DeviceService> _logger;
    private readonly ConcurrentDictionary<string, SerialPort> _serialPorts = new();
    private readonly ConcurrentDictionary<string, TcpClient> _tcpClients = new();
    private readonly ConcurrentDictionary<string, object> _deviceLocks = new();
    private readonly ConcurrentDictionary<string, bool> _openDevices = new();

    public DeviceService(ILogger<DeviceService> logger)
    {
        _logger = logger;
    }

    public Task<bool> OpenDeviceAsync(Device device, object? context = null, int baudRate = 0)
    {
        var key = GetDeviceKey(device);
        if (_openDevices.TryGetValue(key, out var isOpen) && isOpen)
            return Task.FromResult(true);

        try
        {
            var lockObj = _deviceLocks.GetOrAdd(key, _ => new object());
            lock (lockObj)
            {
                switch (device.DeviceCommunicationType)
                {
                    case DeviceCommunicationType.Null:
                        return Task.FromResult(true);

                    case DeviceCommunicationType.SerialPort:
                        return Task.FromResult(OpenSerialPort(device, baudRate));

                    case DeviceCommunicationType.ModbusRTU:
                        return Task.FromResult(OpenSerialPort(device, baudRate));

                    case DeviceCommunicationType.Socket:
                        return Task.FromResult(OpenSocket(device));

                    case DeviceCommunicationType.CAN:
                        _logger.LogInformation("CAN device {Name} open (passthrough)", device.Name);
                        return Task.FromResult(true);

                    case DeviceCommunicationType.CANalystServer:
                        _logger.LogInformation("CANalyst device {Name} open (passthrough)", device.Name);
                        return Task.FromResult(true);

                    default:
                        return Task.FromResult(true);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open device {Name}", device.Name);
            return Task.FromResult(false);
        }
    }

    public Task<bool> CloseDeviceAsync(Device device, object? context = null)
    {
        var key = GetDeviceKey(device);
        try
        {
            var lockObj = _deviceLocks.GetOrAdd(key, _ => new object());
            lock (lockObj)
            {
                switch (device.DeviceCommunicationType)
                {
                    case DeviceCommunicationType.SerialPort:
                    case DeviceCommunicationType.ModbusRTU:
                        if (_serialPorts.TryRemove(key, out var sp))
                        {
                            try { sp.Close(); sp.Dispose(); }
                            catch { }
                        }
                        break;

                    case DeviceCommunicationType.Socket:
                        if (_tcpClients.TryRemove(key, out var tcp))
                        {
                            try { tcp.Close(); tcp.Dispose(); }
                            catch { }
                        }
                        break;
                }

                _openDevices.TryRemove(key, out _);
                _logger.LogInformation("Device {Name} closed", device.Name);
                return Task.FromResult(true);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to close device {Name}", device.Name);
            return Task.FromResult(false);
        }
    }

    public async Task<(bool Success, string Response)> SendAsync(Device device, string data, int timeoutMs = 3000)
    {
        var key = GetDeviceKey(device);

        switch (device.DeviceCommunicationType)
        {
            case DeviceCommunicationType.SerialPort:
            case DeviceCommunicationType.ModbusRTU:
                if (_serialPorts.TryGetValue(key, out var sp) && sp.IsOpen)
                {
                    try
                    {
                        sp.WriteTimeout = timeoutMs;
                        sp.Write(data);
                        return (true, "Sent");
                    }
                    catch (Exception ex)
                    {
                        return (false, ex.Message);
                    }
                }
                return (false, "Serial port not open");

            case DeviceCommunicationType.Socket:
                if (_tcpClients.TryGetValue(key, out var tcp) && tcp.Connected)
                {
                    try
                    {
                        var stream = tcp.GetStream();
                        stream.WriteTimeout = timeoutMs;
                        var bytes = System.Text.Encoding.UTF8.GetBytes(data);
                        await stream.WriteAsync(bytes.AsMemory(0, bytes.Length));
                        return (true, "Sent");
                    }
                    catch (Exception ex)
                    {
                        return (false, ex.Message);
                    }
                }
                return (false, "Socket not connected");

            default:
                return (true, "No send needed");
        }
    }

    public async Task<(bool Success, string Response)> ReceiveAsync(Device device, int timeoutMs = 3000)
    {
        var key = GetDeviceKey(device);

        switch (device.DeviceCommunicationType)
        {
            case DeviceCommunicationType.SerialPort:
            case DeviceCommunicationType.ModbusRTU:
                if (_serialPorts.TryGetValue(key, out var sp) && sp.IsOpen)
                {
                    try
                    {
                        sp.ReadTimeout = timeoutMs;
                        var response = sp.ReadExisting();
                        return (true, response);
                    }
                    catch (TimeoutException)
                    {
                        return (false, "Timeout");
                    }
                    catch (Exception ex)
                    {
                        return (false, ex.Message);
                    }
                }
                return (false, "Serial port not open");

            case DeviceCommunicationType.Socket:
                if (_tcpClients.TryGetValue(key, out var tcp) && tcp.Connected)
                {
                    try
                    {
                        var stream = tcp.GetStream();
                        stream.ReadTimeout = timeoutMs;
                        var buffer = new byte[4096];
                        var bytesRead = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length));
                        var response = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        return (true, response);
                    }
                    catch (Exception ex)
                    {
                        return (false, ex.Message);
                    }
                }
                return (false, "Socket not connected");

            default:
                return (true, "No receive needed");
        }
    }

    public async Task<(bool Success, string Response)> SendAndReceiveAsync(Device device, string data, int timeoutMs = 3000)
    {
        var (sendOk, sendResp) = await SendAsync(device, data, timeoutMs);
        if (!sendOk) return (false, sendResp);

        return await ReceiveAsync(device, timeoutMs);
    }

    private bool OpenSerialPort(Device device, int baudRate = 0)
    {
        var key = GetDeviceKey(device);
        if (_serialPorts.TryGetValue(key, out var existingSp) && existingSp.IsOpen)
            return true;

        if (string.IsNullOrEmpty(device.DeviceComParam))
        {
            _logger.LogWarning("Serial port {Name} has no COM param", device.Name);
            return false;
        }

        try
        {
            var portName = device.DeviceComParam.StartsWith("COM", StringComparison.OrdinalIgnoreCase)
                ? device.DeviceComParam : $"COM{device.DeviceComParam}";

            var sp = new SerialPort(portName, baudRate > 0 ? baudRate : 9600,
                System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One)
            {
                ReadTimeout = 5000,
                WriteTimeout = 5000
            };

            sp.Open();
            _serialPorts[key] = sp;
            _openDevices[key] = true;

            _logger.LogInformation("Serial port {Port} opened for {Name}", portName, device.Name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open serial port for {Name}", device.Name);
            return false;
        }
    }

    private bool OpenSocket(Device device)
    {
        var key = GetDeviceKey(device);
        if (_tcpClients.TryGetValue(key, out var existingTcp) && existingTcp.Connected)
            return true;

        if (string.IsNullOrEmpty(device.DeviceComParam))
        {
            _logger.LogWarning("Socket {Name} has no address param", device.Name);
            return false;
        }

        try
        {
            var parts = device.DeviceComParam.Split(':');
            var host = parts[0];
            var port = parts.Length > 1 && int.TryParse(parts[1], out var p) ? p : 502;

            var tcp = new TcpClient();
            tcp.ConnectAsync(host, port).Wait(TimeSpan.FromSeconds(5));

            _tcpClients[key] = tcp;
            _openDevices[key] = true;

            _logger.LogInformation("Socket {Host}:{Port} opened for {Name}", host, port, device.Name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open socket for {Name}", device.Name);
            return false;
        }
    }

    private static string GetDeviceKey(Device device)
        => $"{device.DeviceCommunicationType}_{device.Name}_{device.DeviceComParam}";
}
