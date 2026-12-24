namespace Travel.Domain.Entities;
public sealed record CarSearchRequest(
    string PickupLocation, string DropoffLocation,
    DateOnly PickupDate, DateOnly DropoffDate);