using Microsoft.AspNetCore.Mvc;
using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Api.Controllers;

[ApiController]
[Route("api/hotels")]
public sealed class HotelsController : ControllerBase
{
    private readonly IHotelProvider _provider;
    public HotelsController(IHotelProvider provider) => _provider = provider;

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string city,
        [FromQuery] DateOnly checkIn,
        [FromQuery] DateOnly checkOut,
        [FromQuery] int guests = 1,
        [FromQuery] int rooms = 1,
        CancellationToken ct = default)
    {
        var req = new HotelSearchRequest(city, checkIn, checkOut, guests, rooms);
        var result = await _provider.SearchAsync(req, ct);
        return Ok(result);
    }
}