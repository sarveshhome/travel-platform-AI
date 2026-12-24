using Travel.Domain.Entities;

namespace Travel.Infrastructure.Mock;

public static class MockCarData
{
    public static IReadOnlyList<CarRental> For(CarSearchRequest r)
    {
        var p = r.PickupDate.ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc);
        var d = r.DropoffDate.ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc);
        return new List<CarRental>
        {
            new("CAR-MOCK-001", "MockRent", "Toyota Corolla", "Economy",
                r.PickupLocation, r.DropoffLocation, p, d, 45.00m, "USD", 10),
            new("CAR-MOCK-002", "MockRent", "Honda CR-V", "SUV",
                r.PickupLocation, r.DropoffLocation, p, d, 72.00m, "USD", 4),
            new("CAR-MOCK-003", "SkyRent", "Tesla Model 3", "Electric",
                r.PickupLocation, r.DropoffLocation, p, d, 95.00m, "USD", 0)
        };
    }
}