using Microsoft.AspNetCore.SignalR;

namespace Edutronix.SignalR
{
    public class RFIDMessage : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
