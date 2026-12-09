using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;

namespace BookStore.BooksService.Application.Interfaces;

public interface IWishlistService
{
    Task<ServiceResult<List<BookResponseDto>>> GetWishlistAsync(int userId);
    Task<ServiceResult<BookResponseDto>> AddToWishlistAsync(int userId, int bookId);
    Task<ServiceResult<string>> RemoveFromWishlistAsync(int userId, int bookId);
}
