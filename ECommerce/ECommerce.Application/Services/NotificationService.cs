using System;
using ECommerce.Application.Notifications;

namespace ECommerce.Application.Services;

public class NotificationService(IEnumerable<INotificationChannel> channels)
{
    public async Task SendNotification(string to, string message)
    {
        foreach (var channel in channels)
        {
            await channel.SendAsync(to, message);
        }
    }
}
