using DataAccess.MSSQL_Data;
using Microsoft.EntityFrameworkCore;
using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;
using System.Buffers;
using System.Text;

namespace Edutronix.MQTT
{
    public class MqttAuth
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MqttAuth> _logger;

        public MqttAuth(IServiceScopeFactory scopeFactory, ILogger<MqttAuth> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        // 🔐 Validate against RFIDDevice table via existing ApplicationDbContext
        private async Task<bool> IsValidAsync(string? username, string? password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var device = await db.rfidDevices
                .AsNoTracking()
                .FirstOrDefaultAsync(d =>
                    d.UserName == username &&
                    d.Password == password &&   // ⚠ later: replace with hash-check
                    d.Enabled);

            return device != null;
        }

        // Called from Program.cs
        public void Configure(MqttServer server)
        {
            // Server start/stop logging
            server.StartedAsync += args =>
            {
                _logger.LogInformation("MQTT server started on TCP 1883.");
                return Task.CompletedTask;
            };

            server.StoppedAsync += args =>
            {
                _logger.LogInformation("MQTT server stopped.");
                return Task.CompletedTask;
            };

            // 🔐 Validate new MQTT client connections (ESP32 etc.) via DB
            server.ValidatingConnectionAsync += async context =>
            {
                bool ok = await IsValidAsync(context.UserName, context.Password);

                if (!ok)
                {
                    context.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
                    _logger.LogWarning(
                        "MQTT auth failed | ClientId={ClientId}, User={User}",
                        context.ClientId,
                        context.UserName
                    );
                }
                else
                {
                    context.ReasonCode = MqttConnectReasonCode.Success;
                    _logger.LogInformation(
                        "MQTT auth success | ClientId={ClientId}, User={User}",
                        context.ClientId,
                        context.UserName
                    );
                }
            };

            // Log and optionally react to publishes
            server.InterceptingPublishAsync += async context =>
            {
                if (context.ClientId == "SERVER")
                    return;

                var topic = context.ApplicationMessage.Topic;
                var payloadSequence = context.ApplicationMessage.Payload;
                var payload = payloadSequence.IsEmpty
                    ? string.Empty
                    : Encoding.UTF8.GetString(payloadSequence.ToArray());

                _logger.LogInformation(
                    "MQTT PUBLISH: ClientId={ClientId}, Topic={Topic}, Payload={Payload}",
                    context.ClientId,
                    topic,
                    payload
                );

                // Example: auto-reply if ESP32 sends a request
                if (topic == "esp32/request")
                {
                    var reply = new MqttApplicationMessageBuilder()
                        .WithTopic("esp32/response")
                        .WithPayload("ACK")
                        .Build();

                    await server.InjectApplicationMessage(
                        new InjectedMqttApplicationMessage(reply));
                }
            };
        }
    }
}
