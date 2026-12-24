using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces;



public interface ICarRentalProvider
{
    Task<IReadOnlyList<CarRental>> SearchAsync(CarSearchRequest request, CancellationToken ct);
}