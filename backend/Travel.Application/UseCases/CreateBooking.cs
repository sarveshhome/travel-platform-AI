using Travel.Domain.Entities;

namespace Travel.Application.UseCases.CreateBooking;

public sealed record CreateBookingCommand(string UserId, string SessionId, decimal TotalAmount, string Currency);

public sealed class CreateBookingHandler
{
    public Task<Booking> HandleAsync(CreateBookingCommand cmd, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(cmd.UserId)) throw new ArgumentException("UserId is required.");
        var booking = new Booking(
            Guid.NewGuid().ToString(), cmd.UserId, cmd.SessionId,
            "Confirmed", cmd.TotalAmount, cmd.Currency, DateTime.UtcNow);
        return Task.FromResult(booking);
    }
}
