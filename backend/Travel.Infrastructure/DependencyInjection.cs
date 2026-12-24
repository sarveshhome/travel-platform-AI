using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Providers;

namespace Travel.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection s, IConfiguration cfg)
    {
        Register<IFlightProvider>(s, cfg, "Flights",
            typeof(MockFlightProvider), typeof(OagFlightProvider));
        Register<IHotelProvider>(s, cfg, "Hotels",
            typeof(MockHotelProvider), typeof(LiveHotelProvider));
        Register<ICarRentalProvider>(s, cfg, "Cars",
            typeof(MockCarRentalProvider), typeof(LiveCarRentalProvider));
        return s;
    }

    private static void Register<T>(
        IServiceCollection s, IConfiguration cfg, string key,
        Type mock, Type live) where T : class
    {
        var mode = cfg[$"Suppliers:{key}:Mode"] ?? "Mock";
        if (mode.Equals("Live", StringComparison.OrdinalIgnoreCase))
        {
            s.AddHttpClient(key).AddTypedClient<T>((http, sp) =>
                (T)ActivatorUtilities.CreateInstance(sp, live, http));
        }
        else
        {
            s.AddSingleton(typeof(T), mock);
        }
    }
}