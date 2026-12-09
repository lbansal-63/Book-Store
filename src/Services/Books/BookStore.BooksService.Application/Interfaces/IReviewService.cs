using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;

namespace BookStore.BooksService.Application.Interfaces;

public interface IReviewService
{
    Task<ServiceResult<List<ReviewResponseDto>>> GetReviewsAsync(int bookId);
    Task<ServiceResult<ReviewResponseDto>> UpsertReviewAsync(int bookId, int userId, string userName, ReviewRequestDto request);
    Task<ServiceResult<string>> DeleteReviewAsync(int bookId, int userId);
}
