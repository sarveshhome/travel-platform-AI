namespace Travel.Application.Dtos;

public sealed record CarRentalDto(
    string CarId, string Supplier, string Model, string Category,
    string PickupLocation, string DropoffLocation,
    DateTime PickupUtc, DateTime DropoffUtc,
    decimal DailyRate, string Currency, int UnitsAvailable);
