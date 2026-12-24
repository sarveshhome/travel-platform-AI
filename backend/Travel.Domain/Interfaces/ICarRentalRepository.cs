using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces;

public interface ICarRentalRepository
{
    Task<IReadOnlyList<CarRental>> SearchAsync(CarSearchRequest request, CancellationToken ct);
}
