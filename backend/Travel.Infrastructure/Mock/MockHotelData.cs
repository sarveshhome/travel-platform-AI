using Travel.Domain.Entities;

namespace Travel.Infrastructure.Mock;

public static class MockHotelData
{
    public static IReadOnlyList<Hotel> For(HotelSearchRequest r)
    {
        return new List<Hotel>
        {
            new("HT-MOCK-001", "Mock Grand Hotel", r.City, "US", 5, 220.00m, "USD", 8, true),
            new("HT-MOCK-002", "Mock City Inn",    r.City, "US", 3, 110.00m, "USD", 20, false),
            new("HT-MOCK-003", "Mock Airport Suites", r.City, "US", 4, 160.50m, "USD", 0, true)
        };
    }
}