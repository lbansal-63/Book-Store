using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;

namespace BookStore.BooksService.Application.Interfaces;

public interface IBookService
{
    Task<ServiceResult<PagedBooksResponseDto>> GetBooksAsync(BookQueryDto query);
    Task<ServiceResult<List<string>>> GetCategoriesAsync();
    Task<ServiceResult<BookResponseDto>> GetBookByIdAsync(int bookId);
    Task<ServiceResult<BookResponseDto>> CreateBookAsync(BookRequestDto request);
    Task<ServiceResult<BookResponseDto>> UpdateBookAsync(int bookId, BookRequestDto request);
    Task<ServiceResult<string>> DeleteBookAsync(int bookId);
    Task<ServiceResult<BookResponseDto>> UpdateStockAsync(int bookId, int quantityChange);
    Task<ServiceResult<List<BookResponseDto>>> ReserveStockAsync(BatchStockRequestDto request);
    Task<ServiceResult<List<BookResponseDto>>> RestoreStockAsync(BatchStockRequestDto request);
}
