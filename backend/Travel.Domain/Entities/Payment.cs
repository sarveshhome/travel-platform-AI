namespace Travel.Domain.Entities;

public sealed record Payment(
    string PaymentId, string BookingId, string UserId,
    decimal Amount, string Currency, string Status,
    DateTime CreatedUtc);
