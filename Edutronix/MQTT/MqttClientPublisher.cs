using MQTTnet;
using MQTTnet.Protocol;
using System.Text;

namespace Edutronix.MQTT
{
    public interface IMqttClientPublisher
    {
        Task PublishAsync(string topic, string payload, bool retain = false);
    }

    public class MqttClientPublisher : IMqttClientPublisher
    {
        private readonly IMqttClient _client;

        public MqttClientPublisher()
        {
            var factory = new MqttClientFactory();
            _client = factory.CreateMqttClient();
        }

        public async Task PublishAsync(string topic, string payload, bool retain = false)
        {
            if (!_client.IsConnected)
            {
                var options = new MqttClientOptionsBuilder()
                    .WithClientId("SERVER")
                    .WithTcpServer("127.0.0.1", 1883) // SAME broker
                                                      // 👇 use DB creds of a valid RFIDDevice
                    .WithCredentials("SERVER", "123456")
                    .WithCleanSession()
                    .Build();

                await _client.ConnectAsync(options);
            }

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(Encoding.UTF8.GetBytes(payload))
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .WithRetainFlag(retain)
                .Build();

            await _client.PublishAsync(message);
        }
    }
}
