namespace Travel.Application.Dtos;

public sealed record FlightDto(
    string FlightId, string Airline, string FlightNumber,
    string Origin, string Destination,
    DateTime DepartureUtc, DateTime ArrivalUtc,
    string CabinClass, decimal Price, string Currency,
    int SeatsAvailable, bool IsRefundable);
