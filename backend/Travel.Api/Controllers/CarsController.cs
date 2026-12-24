using Microsoft.AspNetCore.Mvc;
using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Api.Controllers;

[ApiController]
[Route("api/cars")]
public sealed class CarsController : ControllerBase
{
    private readonly ICarRentalProvider _provider;
    public CarsController(ICarRentalProvider provider) => _provider = provider;

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string pickupLocation,
        [FromQuery] string dropoffLocation,
        [FromQuery] DateOnly pickupDate,
        [FromQuery] DateOnly dropoffDate,
        CancellationToken ct = default)
    {
        var req = new CarSearchRequest(pickupLocation, dropoffLocation, pickupDate, dropoffDate);
        var result = await _provider.SearchAsync(req, ct);
        return Ok(result);
    }
}