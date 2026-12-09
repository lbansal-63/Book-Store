using BookStore.BillingService.Domain.Entities;

namespace BookStore.BillingService.Domain.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetByUserIdAsync(int userId);
    Task<Order?> GetByIdWithDetailsAsync(int orderId);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
}
