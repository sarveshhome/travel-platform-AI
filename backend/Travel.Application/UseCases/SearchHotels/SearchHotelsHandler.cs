using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Application.UseCases.SearchHotels;

public sealed class SearchHotelsHandler
{
    private readonly IHotelProvider _provider;
    public SearchHotelsHandler(IHotelProvider provider) => _provider = provider;

    public Task<IReadOnlyList<Hotel>> HandleAsync(HotelSearchRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.City)) throw new ArgumentException("City is required.");
        if (req.Guests < 1) throw new ArgumentException("Guests must be at least 1.");
        return _provider.SearchAsync(req, ct);
    }
}
