using Travel.Domain.Entities;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Mock;

namespace Travel.Infrastructure.Providers;

public sealed class MockFlightProvider : IFlightProvider
{
    public Task<IReadOnlyList<Flight>> SearchAsync(FlightSearchRequest r, CancellationToken ct)
        => Task.FromResult(MockFlightData.For(r));
}