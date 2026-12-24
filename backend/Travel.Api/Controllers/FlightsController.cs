using Microsoft.AspNetCore.Mvc;
using Travel.Application.UseCases.SearchFlights;
using Travel.Domain.Entities;

namespace Travel.Api.Controllers;

[ApiController]
[Route("api/flights")]
public sealed class FlightsController : ControllerBase
{
    private readonly SearchFlightsHandler _handler;
    public FlightsController(SearchFlightsHandler handler) => _handler = handler;

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string origin,
        [FromQuery] string destination,
        [FromQuery] DateOnly departureDate,
        [FromQuery] DateOnly? returnDate,
        [FromQuery] int passengers = 1,
        [FromQuery] string cabinClass = "Economy",
        CancellationToken ct = default)
    {
        var req = new FlightSearchRequest(origin, destination, departureDate, returnDate, passengers, cabinClass);
        var result = await _handler.HandleAsync(req, ct);
        return Ok(result);
    }
}