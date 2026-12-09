using BookStore.BooksService.Domain.Entities;
using BookStore.BooksService.Domain.Interfaces;
using BookStore.BooksService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.BooksService.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly BookDbContext _context;

    public ReviewRepository(BookDbContext context)
    {
        _context = context;
    }

    public async Task<List<BookReview>> GetByBookIdAsync(int bookId) =>
        await _context.BookReviews
            .AsNoTracking()
            .Where(r => r.BookId == bookId)
            .OrderByDescending(r => r.UpdatedAt)
            .ToListAsync();

    public async Task<BookReview?> GetByBookAndUserAsync(int bookId, int userId) =>
        await _context.BookReviews
            .FirstOrDefaultAsync(r => r.BookId == bookId && r.UserId == userId);

    public async Task<BookReview> AddAsync(BookReview review)
    {
        _context.BookReviews.Add(review);
        await _context.SaveChangesAsync();
        return review;
    }

    public async Task UpdateAsync(BookReview review)
    {
        _context.BookReviews.Update(review);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(BookReview review)
    {
        _context.BookReviews.Remove(review);
        await _context.SaveChangesAsync();
    }

    public async Task<(double AverageRating, int RatingCount)> GetRatingStatsAsync(int bookId)
    {
        var ratings = await _context.BookReviews
            .AsNoTracking()
            .Where(r => r.BookId == bookId)
            .Select(r => r.Rating)
            .ToListAsync();

        if (ratings.Count == 0)
        {
            return (0, 0);
        }

        return (ratings.Average(), ratings.Count);
    }
}
