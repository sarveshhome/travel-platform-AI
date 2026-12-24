using Microsoft.AspNetCore.Mvc;
using Travel.Application.UseCases.SearchHotels;
using Travel.Domain.Entities;

namespace Travel.Api.Controllers;

[ApiController]
[Route("api/hotels")]
public sealed class HotelsController : ControllerBase
{
    private readonly SearchHotelsHandler _handler;
    public HotelsController(SearchHotelsHandler handler) => _handler = handler;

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
        var result = await _handler.HandleAsync(req, ct);
        return Ok(result);
    }
}
