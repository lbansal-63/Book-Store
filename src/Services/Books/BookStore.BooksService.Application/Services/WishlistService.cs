using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;
using BookStore.BooksService.Application.Interfaces;
using BookStore.BooksService.Domain.Entities;
using BookStore.BooksService.Domain.Interfaces;

namespace BookStore.BooksService.Application.Services;

public class WishlistService : IWishlistService
{
    private readonly IWishlistRepository _wishlistRepository;
    private readonly IBookRepository _bookRepository;

    public WishlistService(IWishlistRepository wishlistRepository, IBookRepository bookRepository)
    {
        _wishlistRepository = wishlistRepository;
        _bookRepository = bookRepository;
    }

    public async Task<ServiceResult<List<BookResponseDto>>> GetWishlistAsync(int userId)
    {
        var items = await _wishlistRepository.GetByUserIdAsync(userId);
        var books = items.Select(w => w.Book.ToDto()).ToList();
        return ServiceResult<List<BookResponseDto>>.Ok(books);
    }

    public async Task<ServiceResult<BookResponseDto>> AddToWishlistAsync(int userId, int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return ServiceResult<BookResponseDto>.NotFound("Book not found.");
        }

        var existing = await _wishlistRepository.GetAsync(userId, bookId);
        if (existing is not null)
        {
            return ServiceResult<BookResponseDto>.BadRequest("Book is already in your wishlist.");
        }

        await _wishlistRepository.AddAsync(new WishlistItem
        {
            UserId = userId,
            BookId = bookId,
            CreatedAt = DateTime.UtcNow
        });

        return ServiceResult<BookResponseDto>.Created(book.ToDto(), "Book added to wishlist.");
    }

    public async Task<ServiceResult<string>> RemoveFromWishlistAsync(int userId, int bookId)
    {
        var existing = await _wishlistRepository.GetAsync(userId, bookId);
        if (existing is null)
        {
            return ServiceResult<string>.NotFound("Book not found in wishlist.");
        }

        await _wishlistRepository.DeleteAsync(existing);
        return ServiceResult<string>.Ok("Book removed from wishlist.", "Book removed from wishlist.");
    }
}
