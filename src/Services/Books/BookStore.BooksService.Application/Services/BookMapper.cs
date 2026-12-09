using BookStore.BooksService.Application.DTOs;
using BookStore.BooksService.Domain.Entities;

namespace BookStore.BooksService.Application.Services;

internal static class BookMapper
{
    public static BookResponseDto ToDto(this Book book) => new()
    {
        BookId = book.BookId,
        Title = book.Title,
        Author = book.Author,
        Description = book.Description,
        Category = book.Category,
        Price = book.Price,
        DiscountPrice = book.DiscountPrice,
        Quantity = book.Quantity,
        ImageUrl = book.ImageUrl,
        AverageRating = book.AverageRating,
        RatingCount = book.RatingCount,
        CreatedAt = book.CreatedAt,
        UpdatedAt = book.UpdatedAt
    };

    public static ReviewResponseDto ToDto(this BookReview review) => new()
    {
        ReviewId = review.ReviewId,
        BookId = review.BookId,
        UserId = review.UserId,
        UserName = review.UserName,
        Rating = review.Rating,
        Comment = review.Comment,
        CreatedAt = review.CreatedAt,
        UpdatedAt = review.UpdatedAt
    };
}
