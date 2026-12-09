using BookStore.BooksService.Domain.Entities;

namespace BookStore.BooksService.Domain.Interfaces;

public interface IReviewRepository
{
    Task<List<BookReview>> GetByBookIdAsync(int bookId);

    Task<BookReview?> GetByBookAndUserAsync(int bookId, int userId);

    Task<BookReview> AddAsync(BookReview review);

    Task UpdateAsync(BookReview review);

    Task DeleteAsync(BookReview review);

    Task<(double AverageRating, int RatingCount)> GetRatingStatsAsync(int bookId);
}
