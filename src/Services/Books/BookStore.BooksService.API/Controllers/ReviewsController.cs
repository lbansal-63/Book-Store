using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;
using BookStore.BooksService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.BooksService.API.Controllers;

[Route("api/books/{bookId:int}/reviews")]
[Tags("Book Reviews")]
public class ReviewsController : BaseBookController
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    /// <summary>
    /// List all reviews for a book.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ReviewResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<ReviewResponseDto>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReviews(int bookId) =>
        FromServiceResult(await _reviewService.GetReviewsAsync(bookId));

    /// <summary>
    /// Add or update the logged-in user's review for a book.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ReviewResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ReviewResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpsertReview(int bookId, [FromBody] ReviewRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<ReviewResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(
            await _reviewService.UpsertReviewAsync(bookId, userId, GetCurrentUserName(), request));
    }

    /// <summary>
    /// Delete the logged-in user's review for a book.
    /// </summary>
    [Authorize]
    [HttpDelete]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReview(int bookId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<string>.Fail("Invalid token."));
        }

        return FromServiceResult(await _reviewService.DeleteReviewAsync(bookId, userId));
    }
}
