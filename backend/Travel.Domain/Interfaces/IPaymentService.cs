using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces;

public interface IPaymentService
{
    Task<Payment> ChargeAsync(string bookingId, string userId, decimal amount, string currency, CancellationToken ct);
}
