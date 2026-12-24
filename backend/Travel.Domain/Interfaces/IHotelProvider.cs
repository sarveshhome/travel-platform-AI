
using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces;

public interface IHotelProvider
{
    Task<IReadOnlyList<Hotel>> SearchAsync(HotelSearchRequest request, CancellationToken ct);
}