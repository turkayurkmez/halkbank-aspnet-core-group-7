using System;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Notifications;

public class WhatsAppChannel(ILogger<WhatsAppChannel> logger) : INotificationChannel
{
    public string Name => "WhatsApp";

    public async Task SendAsync(string to, string message)
    {
        logger.LogInformation("[{Channel}] {to} -> {message}",Name, to, message);
        await Task.CompletedTask;
    }
}
