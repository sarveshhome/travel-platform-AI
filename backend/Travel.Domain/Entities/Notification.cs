namespace Travel.Domain.Entities;

public sealed record Notification(
    string NotificationId, string UserId, string Channel,
    string Subject, string Body, DateTime SentUtc, bool Success);
