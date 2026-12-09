using BookStore.BillingService.Domain.Entities;
using BookStore.BillingService.Domain.Interfaces;
using BookStore.BillingService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.BillingService.Infrastructure.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly BillingDbContext _context;

    public PaymentRepository(BillingDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetByOrderIdAsync(int orderId) =>
        await _context.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);

    public async Task AddAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Payment payment)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();
    }
}
