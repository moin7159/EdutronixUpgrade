using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;

namespace Edutronix.MQTT
{
    public class MqttServerHolder
    {
        public MqttServer? Server { get; set; }
    }
    public interface IEsp32CommandService
    {
        Task SendCommandAsync(string topic, string payload, bool retain = false);
    }

    public class Esp32CommandService : IEsp32CommandService
    {
        private readonly MqttServerHolder _holder;

        public Esp32CommandService(MqttServerHolder holder)
        {
            _holder = holder;
        }

        public async Task SendCommandAsync(string topic, string payload, bool retain = false)
        {
            var server = _holder.Server;

            if (server == null)
                throw new InvalidOperationException("MQTT server not started");

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(payload)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .WithRetainFlag(retain)
                .Build();

            await server.InjectApplicationMessage(
                new InjectedMqttApplicationMessage(message)
                {
                    SenderClientId = "SERVER"
                });
        }
    }
}
