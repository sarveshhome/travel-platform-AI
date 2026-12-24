using Travel.Domain.Entities;

namespace Travel.Infrastructure.Mock;

public static class MockFlightData
{
    public static IReadOnlyList<Flight> For(FlightSearchRequest r)
    {
        var dep = r.DepartureDate.ToDateTime(new TimeOnly(8, 0), DateTimeKind.Utc);
        return new List<Flight>
        {
            new("FL-MOCK-001", "MockAir", "MA101", r.Origin, r.Destination,
                dep, dep.AddHours(7), r.CabinClass, 540.00m, "USD", 12, true),
            new("FL-MOCK-002", "MockAir", "MA205", r.Origin, r.Destination,
                dep.AddHours(4), dep.AddHours(12), r.CabinClass, 610.50m, "USD", 5, true),
            new("FL-MOCK-003", "SkyMock", "SM77", r.Origin, r.Destination,
                dep.AddHours(9), dep.AddHours(17), r.CabinClass, 498.75m, "USD", 0, false)
        };
    }
}