using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;
using BookStore.BooksService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.BooksService.API.Controllers;

[Authorize]
[Route("api/books/wishlist")]
[Tags("Wishlist")]
public class WishlistController : BaseBookController
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    /// <summary>
    /// List saved wishlist books for the logged-in user.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<BookResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWishlist()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<List<BookResponseDto>>.Fail("Invalid token."));
        }

        return FromServiceResult(await _wishlistService.GetWishlistAsync(userId));
    }

    /// <summary>
    /// Add a book to the logged-in user's wishlist.
    /// </summary>
    [HttpPost("{bookId:int}")]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddToWishlist(int bookId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<BookResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(await _wishlistService.AddToWishlistAsync(userId, bookId));
    }

    /// <summary>
    /// Remove a book from the logged-in user's wishlist.
    /// </summary>
    [HttpDelete("{bookId:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFromWishlist(int bookId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<string>.Fail("Invalid token."));
        }

        return FromServiceResult(await _wishlistService.RemoveFromWishlistAsync(userId, bookId));
    }
}
