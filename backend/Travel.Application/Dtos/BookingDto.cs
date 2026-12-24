namespace Travel.Application.Dtos;

public sealed record BookingDto(
    string BookingId, string UserId, string SessionId,
    string Status, decimal TotalAmount, string Currency,
    DateTime CreatedUtc);
