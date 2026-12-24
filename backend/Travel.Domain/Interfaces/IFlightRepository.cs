using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces;

public interface IFlightRepository
{
    Task<IReadOnlyList<Flight>> SearchAsync(FlightSearchRequest request, CancellationToken ct);
}
