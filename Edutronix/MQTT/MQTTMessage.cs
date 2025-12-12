namespace Edutronix.MQTT
{
    public class MQTTMessage
    {
        public string? Topic { get; set; }
        Payload Payload { get; set; }
        public bool Retain { get; set; } = false;
    }
}
