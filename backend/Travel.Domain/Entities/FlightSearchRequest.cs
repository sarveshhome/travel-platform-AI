namespace Travel.Domain.Entities;

public sealed record FlightSearchRequest(
    string Origin,
    string Destination,
    DateOnly DepartureDate,
    DateOnly? ReturnDate,
    int Passengers,
    string CabinClass);