using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;
using System.Text;

namespace Edutronix.MQTT
{
    public interface IEsp32CommandService
    {
        Task SendCommandAsync(string topic, string payload, bool retain = false);
    }

    public class Esp32CommandService : IEsp32CommandService
    {
        private readonly MqttServer _mqttServer;

        public Esp32CommandService(MqttServer mqttServer)
        {
            _mqttServer = mqttServer;
        }

        public async Task SendCommandAsync(string topic, string payload, bool retain = false)
        {
            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(Encoding.UTF8.GetBytes(payload))
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .WithRetainFlag(retain)
                .Build();

            await _mqttServer.InjectApplicationMessage(
                new InjectedMqttApplicationMessage(message));
        }
    }
}
