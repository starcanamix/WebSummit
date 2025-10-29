using Microsoft.AspNetCore.SignalR;

namespace Inovatec.WebSummit.Hubs.NotificationHub
{
    public class NotificationHub : Hub
    {
        public async Task SendNotification(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveNotification", message);
        }
    }
}