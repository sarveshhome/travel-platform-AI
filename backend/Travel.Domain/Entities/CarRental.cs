namespace Travel.Domain.Entities;

public sealed record CarRental(
    string CarId, string Supplier, string Model, string Category,
    string PickupLocation, string DropoffLocation,
    DateTime PickupUtc, DateTime DropoffUtc,
    decimal DailyRate, string Currency, int UnitsAvailable);