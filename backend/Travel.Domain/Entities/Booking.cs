namespace Travel.Domain.Entities;

public sealed record Booking(
    string BookingId, string UserId, string SessionId,
    string Status, decimal TotalAmount, string Currency,
    DateTime CreatedUtc);
