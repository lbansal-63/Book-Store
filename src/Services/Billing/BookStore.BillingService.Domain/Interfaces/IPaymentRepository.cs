using BookStore.BillingService.Domain.Entities;

namespace BookStore.BillingService.Domain.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByOrderIdAsync(int orderId);
    Task AddAsync(Payment payment);
    Task UpdateAsync(Payment payment);
}
