using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;
using BookStore.BooksService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.BooksService.API.Controllers;

[Route("api/books")]
[Tags("Books Catalog & Inventory")]
public class BooksController : BaseBookController
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// List books with search, filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedBooksResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBooks([FromQuery] BookQueryDto query) =>
        FromServiceResult(await _bookService.GetBooksAsync(query));

    /// <summary>
    /// Get all distinct book categories.
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories() =>
        FromServiceResult(await _bookService.GetCategoriesAsync());

    /// <summary>
    /// Get full details for a single book by BookId.
    /// </summary>
    [HttpGet("{bookId:int}")]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBookById(int bookId) =>
        FromServiceResult(await _bookService.GetBookByIdAsync(bookId));

    /// <summary>
    /// Create a new book in the catalog.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBook([FromBody] BookRequestDto request)
    {
        var result = await _bookService.CreateBookAsync(request);
        if (result.StatusCode == StatusCodes.Status201Created && result.Response.Data is not null)
        {
            return CreatedAtAction(nameof(GetBookById), new { bookId = result.Response.Data.BookId }, result.Response);
        }

        return FromServiceResult(result);
    }

    /// <summary>
    /// Update an existing book.
    /// </summary>
    [Authorize]
    [HttpPut("{bookId:int}")]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBook(int bookId, [FromBody] BookRequestDto request) =>
        FromServiceResult(await _bookService.UpdateBookAsync(bookId, request));

    /// <summary>
    /// Delete a book by BookId.
    /// </summary>
    [Authorize]
    [HttpDelete("{bookId:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBook(int bookId) =>
        FromServiceResult(await _bookService.DeleteBookAsync(bookId));

    /// <summary>
    /// Adjust stock for a single book (negative to deduct, positive to restore/add).
    /// </summary>
    [Authorize]
    [HttpPatch("{bookId:int}/stock")]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStock(int bookId, [FromBody] StockUpdateRequestDto request) =>
        FromServiceResult(await _bookService.UpdateStockAsync(bookId, request.QuantityChange));

    /// <summary>
    /// Atomically deduct stock for multiple books in one request.
    /// </summary>
    [Authorize]
    [HttpPost("reserve-stock")]
    [ProducesResponseType(typeof(ApiResponse<List<BookResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<BookResponseDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReserveStock([FromBody] BatchStockRequestDto request) =>
        FromServiceResult(await _bookService.ReserveStockAsync(request));

    /// <summary>
    /// Atomically restore stock for multiple books in one request.
    /// </summary>
    [Authorize]
    [HttpPost("restore-stock")]
    [ProducesResponseType(typeof(ApiResponse<List<BookResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<BookResponseDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RestoreStock([FromBody] BatchStockRequestDto request) =>
        FromServiceResult(await _bookService.RestoreStockAsync(request));
}
