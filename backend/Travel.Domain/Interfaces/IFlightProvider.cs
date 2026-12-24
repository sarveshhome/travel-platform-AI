using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces;

public interface IFlightProvider
{
    Task<IReadOnlyList<Flight>> SearchAsync(FlightSearchRequest request, CancellationToken ct);
}