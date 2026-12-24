namespace Travel.Application.Dtos;

public sealed record HotelDto(
    string HotelId, string Name, string City, string Country,
    int StarRating, decimal NightlyRate, string Currency,
    int RoomsAvailable, bool FreeCancellation);
