using BookStore.BillingService.Domain.Entities;

namespace BookStore.BillingService.Domain.Interfaces;

public interface ICartRepository
{
    Task<List<CartItem>> GetByUserIdAsync(int userId);
    Task<CartItem?> GetByIdAsync(int cartItemId);
    Task<CartItem?> GetByUserAndBookAsync(int userId, int bookId);
    Task AddAsync(CartItem item);
    Task UpdateAsync(CartItem item);
    Task DeleteAsync(CartItem item);
    Task DeleteRangeAsync(IEnumerable<CartItem> items);
    Task ClearUserCartAsync(int userId);
}
