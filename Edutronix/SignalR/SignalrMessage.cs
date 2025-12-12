namespace Edutronix.SignalR
{
    public class SignalrMessage
    {
        public int Code { get; set; }
        public string Action { get; set; }
        public string From { get; set; }
        public string Message { get; set; }
        public Object Data { get; set; }

    }
}
