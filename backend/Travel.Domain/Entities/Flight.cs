namespace Travel.Domain.Entities;

public sealed record Flight(
    string FlightId, string Airline, string FlightNumber,
    string Origin, string Destination,
    DateTime DepartureUtc, DateTime ArrivalUtc,
    string CabinClass, decimal Price, string Currency,
    int SeatsAvailable, bool IsRefundable);
