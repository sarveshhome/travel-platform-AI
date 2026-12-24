namespace Travel.Domain.Entities;

public sealed record Hotel(
    string HotelId, string Name, string City, string Country,
    int StarRating, decimal NightlyRate, string Currency,
    int RoomsAvailable, bool FreeCancellation);
