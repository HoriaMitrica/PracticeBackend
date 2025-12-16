using TaskManagement.Application.Common.Enums;
using TaskManagement.Application.Common.Interfaces;

namespace TaskManagement.Infrastructure.Notifications;

/// <summary>
/// Factory pattern implementation for creating notification services
/// </summary>
public class NotificationFactory
{
    private readonly IServiceProvider _serviceProvider;

    public NotificationFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public INotificationService CreateNotificationService(NotificationType notificationType)
    {
        return notificationType switch
        {
            NotificationType.Email => (INotificationService)_serviceProvider.GetService(typeof(EmailNotificationService))!,
            NotificationType.Sms => (INotificationService)_serviceProvider.GetService(typeof(SmsNotificationService))!,
            NotificationType.Push => (INotificationService)_serviceProvider.GetService(typeof(PushNotificationService))!,
            _ => throw new ArgumentException($"Unsupported notification type: {notificationType}", nameof(notificationType))
        };
    }
}
