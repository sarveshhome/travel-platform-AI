using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Infrastructure.Providers;

public sealed class LiveCarRentalProvider : ICarRentalProvider
{
    private readonly HttpClient _client;
    public LiveCarRentalProvider(HttpClient client) => _client = client;

    public Task<IReadOnlyList<CarRental>> SearchAsync(CarSearchRequest r, CancellationToken ct)
        => throw new NotImplementedException("Live car rental provider not yet implemented.");
}
