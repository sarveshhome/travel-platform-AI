using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces;

public interface IHotelRepository
{
    Task<IReadOnlyList<Hotel>> SearchAsync(HotelSearchRequest request, CancellationToken ct);
}
