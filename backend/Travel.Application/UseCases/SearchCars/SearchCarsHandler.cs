using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Application.UseCases.SearchCars;

public sealed class SearchCarsHandler
{
    private readonly ICarRentalProvider _provider;
    public SearchCarsHandler(ICarRentalProvider provider) => _provider = provider;

    public Task<IReadOnlyList<CarRental>> HandleAsync(CarSearchRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.PickupLocation)) throw new ArgumentException("PickupLocation is required.");
        return _provider.SearchAsync(req, ct);
    }
}
