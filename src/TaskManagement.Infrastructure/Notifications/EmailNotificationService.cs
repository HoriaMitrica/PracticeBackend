using TaskManagement.Application.Common.Interfaces;

namespace TaskManagement.Infrastructure.Notifications;

/// <summary>
/// Email notification service implementation
/// </summary>
public class EmailNotificationService : INotificationService
{
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(ILogger<EmailNotificationService> logger)
    {
        _logger = logger;
    }

    public async Task SendAsync(string recipient, string subject, string message, CancellationToken cancellationToken = default)
    {
        // Simulate email sending
        _logger.LogInformation("Sending email to {Recipient} with subject: {Subject}", recipient, subject);
        
        // In production, integrate with services like SendGrid, AWS SES, etc.
        await Task.Delay(100, cancellationToken); // Simulate async operation
        
        _logger.LogInformation("Email sent successfully to {Recipient}", recipient);
    }
}
