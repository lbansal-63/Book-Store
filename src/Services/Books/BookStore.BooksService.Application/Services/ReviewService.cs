using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;
using BookStore.BooksService.Application.Interfaces;
using BookStore.BooksService.Domain.Entities;
using BookStore.BooksService.Domain.Interfaces;

namespace BookStore.BooksService.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IBookRepository _bookRepository;

    public ReviewService(IReviewRepository reviewRepository, IBookRepository bookRepository)
    {
        _reviewRepository = reviewRepository;
        _bookRepository = bookRepository;
    }

    public async Task<ServiceResult<List<ReviewResponseDto>>> GetReviewsAsync(int bookId)
    {
        if (!await _bookRepository.ExistsAsync(bookId))
        {
            return ServiceResult<List<ReviewResponseDto>>.NotFound("Book not found.");
        }

        var reviews = await _reviewRepository.GetByBookIdAsync(bookId);
        return ServiceResult<List<ReviewResponseDto>>.Ok(reviews.Select(r => r.ToDto()).ToList());
    }

    public async Task<ServiceResult<ReviewResponseDto>> UpsertReviewAsync(
        int bookId,
        int userId,
        string userName,
        ReviewRequestDto request)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return ServiceResult<ReviewResponseDto>.NotFound("Book not found.");
        }

        var now = DateTime.UtcNow;
        var existing = await _reviewRepository.GetByBookAndUserAsync(bookId, userId);

        BookReview savedReview;
        if (existing is null)
        {
            savedReview = await _reviewRepository.AddAsync(new BookReview
            {
                BookId = bookId,
                UserId = userId,
                UserName = string.IsNullOrWhiteSpace(userName) ? $"User #{userId}" : userName,
                Rating = request.Rating,
                Comment = request.Comment?.Trim(),
                CreatedAt = now,
                UpdatedAt = now
            });
        }
        else
        {
            existing.UserName = string.IsNullOrWhiteSpace(userName) ? existing.UserName : userName;
            existing.Rating = request.Rating;
            existing.Comment = request.Comment?.Trim();
            existing.UpdatedAt = now;
            await _reviewRepository.UpdateAsync(existing);
            savedReview = existing;
        }

        await RecalculateBookRatingAsync(book);
        return ServiceResult<ReviewResponseDto>.Ok(savedReview.ToDto(), "Review saved successfully.");
    }

    public async Task<ServiceResult<string>> DeleteReviewAsync(int bookId, int userId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return ServiceResult<string>.NotFound("Book not found.");
        }

        var existing = await _reviewRepository.GetByBookAndUserAsync(bookId, userId);
        if (existing is null)
        {
            return ServiceResult<string>.NotFound("Review not found.");
        }

        await _reviewRepository.DeleteAsync(existing);
        await RecalculateBookRatingAsync(book);

        return ServiceResult<string>.Ok("Review deleted successfully.", "Review deleted successfully.");
    }

    private async Task RecalculateBookRatingAsync(Book book)
    {
        var (avg, count) = await _reviewRepository.GetRatingStatsAsync(book.BookId);
        book.AverageRating = Math.Round(avg, 2);
        book.RatingCount = count;
        book.UpdatedAt = DateTime.UtcNow;
        await _bookRepository.UpdateAsync(book);
    }
}
