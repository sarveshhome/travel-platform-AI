using Travel.Domain.Entities;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Mock;

namespace Travel.Infrastructure.Providers;

public sealed class MockHotelProvider : IHotelProvider
{
    public Task<IReadOnlyList<Hotel>> SearchAsync(HotelSearchRequest r, CancellationToken ct)
        => Task.FromResult(MockHotelData.For(r));
}
