using BookStore.BillingService.Domain.Entities;
using BookStore.BillingService.Domain.Interfaces;
using BookStore.BillingService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.BillingService.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly BillingDbContext _context;

    public CartRepository(BillingDbContext context)
    {
        _context = context;
    }

    public async Task<List<CartItem>> GetByUserIdAsync(int userId) =>
        await _context.CartItems
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync();

    public async Task<CartItem?> GetByIdAsync(int cartItemId) =>
        await _context.CartItems.FindAsync(cartItemId);

    public async Task<CartItem?> GetByUserAndBookAsync(int userId, int bookId) =>
        await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.BookId == bookId);

    public async Task AddAsync(CartItem item)
    {
        await _context.CartItems.AddAsync(item);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CartItem item)
    {
        _context.CartItems.Update(item);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(CartItem item)
    {
        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteRangeAsync(IEnumerable<CartItem> items)
    {
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
    }

    public async Task ClearUserCartAsync(int userId)
    {
        var items = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
        if (items.Count > 0)
        {
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
}
