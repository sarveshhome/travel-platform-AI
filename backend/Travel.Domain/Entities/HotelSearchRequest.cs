namespace Travel.Domain.Entities;
public sealed record HotelSearchRequest(
    string City, DateOnly CheckIn, DateOnly CheckOut, int Guests, int Rooms);