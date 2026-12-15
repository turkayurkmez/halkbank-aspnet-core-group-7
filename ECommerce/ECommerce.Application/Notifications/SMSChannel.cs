using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Notifications;

public class SMSChannel(ILogger<SMSChannel> logger) : INotificationChannel
{
    public string Name => "SMS";

    public Task SendAsync(string to, string message)
    {
        logger.LogInformation("[{Channel}] {to} -> {Message}", Name, to, message);
        return Task.CompletedTask;
    }
}