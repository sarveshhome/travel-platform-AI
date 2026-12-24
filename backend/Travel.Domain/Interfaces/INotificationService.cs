using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces;

public interface INotificationService
{
    Task<Notification> SendAsync(string userId, string channel, string subject, string body, CancellationToken ct);
}
