using BookStore.BooksService.Domain.Entities;
using BookStore.BooksService.Domain.Interfaces;
using BookStore.BooksService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.BooksService.Infrastructure.Repositories;

public class WishlistRepository : IWishlistRepository
{
    private readonly BookDbContext _context;

    public WishlistRepository(BookDbContext context)
    {
        _context = context;
    }

    public async Task<List<WishlistItem>> GetByUserIdAsync(int userId) =>
        await _context.WishlistItems
            .AsNoTracking()
            .Include(w => w.Book)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();

    public async Task<WishlistItem?> GetAsync(int userId, int bookId) =>
        await _context.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.BookId == bookId);

    public async Task<WishlistItem> AddAsync(WishlistItem item)
    {
        _context.WishlistItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task DeleteAsync(WishlistItem item)
    {
        _context.WishlistItems.Remove(item);
        await _context.SaveChangesAsync();
    }
}
