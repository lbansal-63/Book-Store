using BookStore.BillingService.Domain.Entities;
using BookStore.BillingService.Domain.Interfaces;
using BookStore.BillingService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.BillingService.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly BillingDbContext _context;

    public OrderRepository(BillingDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetByUserIdAsync(int userId) =>
        await _context.Orders
            .Include(o => o.Items)
            .Include(o => o.Payment)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public async Task<Order?> GetByIdWithDetailsAsync(int orderId) =>
        await _context.Orders
            .Include(o => o.Items)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

    public async Task AddAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
    }
}
