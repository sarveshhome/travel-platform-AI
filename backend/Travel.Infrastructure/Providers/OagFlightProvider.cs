using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Infrastructure.Providers;

public sealed class OagFlightProvider : IFlightProvider
{
    private readonly HttpClient _client;
    private readonly ILogger<OagFlightProvider> _logger;

    public OagFlightProvider(HttpClient client, IConfiguration cfg, ILogger<OagFlightProvider> logger)
    {
        _client = client;
        _logger = logger;
        _client.BaseAddress = new Uri(cfg["Suppliers:Flights:BaseUrl"] ?? "https://api.oag.com");
        var key = cfg["Suppliers:Flights:SubscriptionKey"] ?? "";
        if (!string.IsNullOrEmpty(key))
            _client.DefaultRequestHeaders.Add("Subscription-Key", key);
    }

    public async Task<IReadOnlyList<Flight>> SearchAsync(FlightSearchRequest r, CancellationToken ct)
    {
        var @params = new Dictionary<string, string>
        {
            ["DepartureDateTime"] = r.DepartureDate.ToString("yyyy-MM-dd"),
            ["ArrivalDateTime"]   = (r.ReturnDate ?? r.DepartureDate).ToString("yyyy-MM-dd"),
            ["DepartureAirport"]  = r.Origin,
            ["ArrivalAirport"]    = r.Destination,
            ["CodeType"]          = "IATA,ICAO",
            ["version"]           = "v2"
        };

        var qs = await new FormUrlEncodedContent(@params).ReadAsStringAsync(ct);
        var response = await _client.GetAsync($"flight-instances/?{qs}", ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(json);
        return Map(doc, r);
    }

    private IReadOnlyList<Flight> Map(JsonDocument doc, FlightSearchRequest r)
    {
        var list = new List<Flight>();
        if (!doc.RootElement.TryGetProperty("data", out var data)) return list;
        foreach (var item in data.EnumerateArray())
        {
            try
            {
                var id = item.GetProperty("flightInstanceId").GetString() ?? Guid.NewGuid().ToString();
                var airline = item.TryGetProperty("airline", out var a) ? a.GetProperty("name").GetString() ?? "Unknown" : "Unknown";
                var fnum = item.TryGetProperty("flightNumber", out var fn) ? fn.GetString() ?? "" : "";
                var origin = item.TryGetProperty("departure", out var dep) ? dep.GetProperty("airport").GetString() ?? r.Origin : r.Origin;
                var dest = item.TryGetProperty("arrival", out var arr) ? arr.GetProperty("airport").GetString() ?? r.Destination : r.Destination;
                var depTime = item.TryGetProperty("departure", out var dt) && dt.TryGetProperty("scheduledTime", out var st)
                    ? DateTime.Parse(st.GetString()!) : DateTime.UtcNow;
                var arrTime = item.TryGetProperty("arrival", out var at) && at.TryGetProperty("scheduledTime", out var ast)
                    ? DateTime.Parse(ast.GetString()!) : depTime.AddHours(3);

                list.Add(new Flight(id, airline, fnum, origin, dest, depTime, arrTime,
                    r.CabinClass, 0m, "USD", 0, true));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Skipping malformed OAG item");
            }
        }
        return list;
    }
}