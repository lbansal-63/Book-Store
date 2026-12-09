using BookStore.BooksService.Domain.Entities;
using BookStore.BooksService.Domain.Interfaces;
using BookStore.BooksService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.BooksService.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly BookDbContext _context;

    public BookRepository(BookDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Book> Items, int TotalCount)> GetPagedAsync(
        string? search,
        string? category,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortBy,
        int page,
        int pageSize)
    {
        IQueryable<Book> query = _context.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(b =>
                EF.Functions.ILike(b.Title, pattern) ||
                EF.Functions.ILike(b.Author, pattern));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim();
            query = query.Where(b => EF.Functions.ILike(b.Category, cat));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(b => (b.DiscountPrice ?? b.Price) >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(b => (b.DiscountPrice ?? b.Price) <= maxPrice.Value);
        }

        query = sortBy?.Trim().ToLowerInvariant() switch
        {
            "price_asc" => query.OrderBy(b => b.DiscountPrice ?? b.Price).ThenBy(b => b.BookId),
            "price_desc" => query.OrderByDescending(b => b.DiscountPrice ?? b.Price).ThenBy(b => b.BookId),
            "title" => query.OrderBy(b => b.Title).ThenBy(b => b.BookId),
            "rating" => query.OrderByDescending(b => b.AverageRating).ThenByDescending(b => b.RatingCount),
            _ => query.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.BookId)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<List<string>> GetCategoriesAsync() =>
        await _context.Books
            .AsNoTracking()
            .Select(b => b.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

    public async Task<Book?> GetByIdAsync(int bookId) =>
        await _context.Books.FirstOrDefaultAsync(b => b.BookId == bookId);

    public async Task<Book> AddAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task UpdateAsync(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Book book)
    {
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int bookId) =>
        await _context.Books.AnyAsync(b => b.BookId == bookId);

    public async Task<(bool Success, string? Error, List<Book> UpdatedBooks)> AdjustStockBatchAsync(
        IReadOnlyList<(int BookId, int QuantityDelta)> adjustments)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var bookIds = adjustments.Select(a => a.BookId).Distinct().ToList();
        var books = await _context.Books
            .Where(b => bookIds.Contains(b.BookId))
            .ToDictionaryAsync(b => b.BookId);

        var updatedBooks = new List<Book>();
        var now = DateTime.UtcNow;

        foreach (var (bookId, delta) in adjustments)
        {
            if (!books.TryGetValue(bookId, out var book))
            {
                await transaction.RollbackAsync();
                return (false, $"Book with ID {bookId} not found.", new List<Book>());
            }

            if (book.Quantity + delta < 0)
            {
                await transaction.RollbackAsync();
                return (false, $"Insufficient stock for '{book.Title}'.", new List<Book>());
            }

            book.Quantity += delta;
            book.UpdatedAt = now;
            updatedBooks.Add(book);
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return (true, null, updatedBooks);
    }
}
