using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Infrastructure.Providers;

public sealed class LiveHotelProvider : IHotelProvider
{
    private readonly HttpClient _client;
    public LiveHotelProvider(HttpClient client) => _client = client;

    public Task<IReadOnlyList<Hotel>> SearchAsync(HotelSearchRequest r, CancellationToken ct)
        => throw new NotImplementedException("Live hotel provider not yet implemented.");
}
