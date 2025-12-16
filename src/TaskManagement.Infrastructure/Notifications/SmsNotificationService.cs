using TaskManagement.Application.Common.Interfaces;

namespace TaskManagement.Infrastructure.Notifications;

/// <summary>
/// SMS notification service implementation
/// </summary>
public class SmsNotificationService : INotificationService
{
    private readonly ILogger<SmsNotificationService> _logger;

    public SmsNotificationService(ILogger<SmsNotificationService> logger)
    {
        _logger = logger;
    }

    public async Task SendAsync(string recipient, string subject, string message, CancellationToken cancellationToken = default)
    {
        // Simulate SMS sending
        _logger.LogInformation("Sending SMS to {Recipient}: {Message}", recipient, message);
        
        // In production, integrate with services like Twilio, AWS SNS, etc.
        await Task.Delay(100, cancellationToken);
        
        _logger.LogInformation("SMS sent successfully to {Recipient}", recipient);
    }
}
