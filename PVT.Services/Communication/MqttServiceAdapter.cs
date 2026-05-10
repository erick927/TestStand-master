using System.Text;
using MQTTnet;
using MQTTnet.Client;
using Microsoft.Extensions.Logging;

namespace PVT.Services.Communication;

public class MqttServiceAdapter : IDisposable
{
    private readonly ILogger<MqttServiceAdapter> _logger;
    private IMqttClient? _mqttClient;
    private MqttClientOptions? _clientOptions;

    public event Action<bool>? ConnectionStatusChanged;
    public event Action<string, string>? MessageReceived;

    public bool IsConnected => _mqttClient?.IsConnected ?? false;

    public MqttServiceAdapter(ILogger<MqttServiceAdapter> logger)
    {
        _logger = logger;
        Initialize();
    }

    private void Initialize()
    {
        _mqttClient = new MqttFactory().CreateMqttClient();

        _mqttClient.DisconnectedAsync += e =>
        {
            _logger.LogWarning("MQTT disconnected: {Reason}", e.Reason);
            ConnectionStatusChanged?.Invoke(false);
            return Task.CompletedTask;
        };

        _mqttClient.ApplicationMessageReceivedAsync += e =>
        {
            var topic = e.ApplicationMessage.Topic;
            var payload = e.ApplicationMessage.PayloadSegment;
            var msg = Encoding.UTF8.GetString(payload);
            _logger.LogDebug("MQTT received: Topic={Topic}", topic);
            MessageReceived?.Invoke(topic, msg);
            return Task.CompletedTask;
        };

        _mqttClient.ConnectedAsync += e =>
        {
            _logger.LogInformation("MQTT connected: {Result}", e.ConnectResult.ResultCode);
            ConnectionStatusChanged?.Invoke(true);
            return Task.CompletedTask;
        };
    }

    public async Task ConnectAsync(string clientId, string ip, int port,
        string? userName = null, string? password = null)
    {
        if (_mqttClient == null) Initialize();

        var optionsBuilder = new MqttClientOptionsBuilder()
            .WithClientId(clientId)
            .WithTcpServer(ip, port);

        if (!string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(password))
            optionsBuilder.WithCredentials(userName, password);

        _clientOptions = optionsBuilder.Build();

        await _mqttClient!.ConnectAsync(_clientOptions);
    }

    public async Task DisconnectAsync()
    {
        if (_mqttClient != null && _mqttClient.IsConnected)
            await _mqttClient.DisconnectAsync();
    }

    public async Task SubscribeAsync(string topic)
    {
        if (_mqttClient == null || string.IsNullOrEmpty(topic)) return;
        await _mqttClient.SubscribeAsync(new MqttTopicFilterBuilder().WithTopic(topic).Build());
    }

    public async Task PublishAsync(string topic, string payload)
    {
        if (_mqttClient == null) return;
        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .Build();
        await _mqttClient.PublishAsync(message);
    }

    public void Dispose()
    {
        _mqttClient?.Dispose();
    }
}
