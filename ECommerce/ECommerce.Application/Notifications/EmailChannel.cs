using System;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Notifications;

public class EmailChannel(ILogger<EmailChannel> logger) : INotificationChannel
{
    public string Name => "E-posta";

    public Task SendAsync(string to, string message)
    {
        logger.LogInformation("[{Channel}] {to} -> {Message}", Name, to, message);
        return Task.CompletedTask;
    }
}
