using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Application.UseCases.SearchFlights;

public sealed class SearchFlightsHandler
{
    private readonly IFlightProvider _provider;
    public SearchFlightsHandler(IFlightProvider provider) => _provider = provider;

    public Task<IReadOnlyList<Flight>> HandleAsync(FlightSearchRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Origin) || string.IsNullOrWhiteSpace(req.Destination))
            throw new ArgumentException("Origin and Destination are required.");
        if (req.Passengers < 1 || req.Passengers > 9)
            throw new ArgumentException("Passengers must be between 1 and 9.");
        return _provider.SearchAsync(req, ct);
    }
}