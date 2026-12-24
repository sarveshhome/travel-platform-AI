using Travel.Domain.Entities;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Mock;

namespace Travel.Infrastructure.Providers;

public sealed class MockCarRentalProvider : ICarRentalProvider
{
    public Task<IReadOnlyList<CarRental>> SearchAsync(CarSearchRequest r, CancellationToken ct)
        => Task.FromResult(MockCarData.For(r));
}
