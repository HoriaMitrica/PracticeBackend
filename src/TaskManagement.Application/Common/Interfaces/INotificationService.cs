namespace TaskManagement.Application.Common.Interfaces;

public interface INotificationService
{
    Task SendAsync(string recipient, string subject, string message, CancellationToken cancellationToken = default);
}
