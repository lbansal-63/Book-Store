using BookStore.BooksService.Application.Common;
using BookStore.BooksService.Application.DTOs;
using BookStore.BooksService.Application.Interfaces;
using BookStore.BooksService.Domain.Entities;
using BookStore.BooksService.Domain.Interfaces;

namespace BookStore.BooksService.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<ServiceResult<PagedBooksResponseDto>> GetBooksAsync(BookQueryDto query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize switch
        {
            < 1 => 10,
            > 100 => 100,
            _ => query.PageSize
        };

        var (items, totalCount) = await _bookRepository.GetPagedAsync(
            query.Search,
            query.Category,
            query.MinPrice,
            query.MaxPrice,
            query.SortBy,
            page,
            pageSize);

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return ServiceResult<PagedBooksResponseDto>.Ok(new PagedBooksResponseDto
        {
            Items = items.Select(b => b.ToDto()).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    public async Task<ServiceResult<List<string>>> GetCategoriesAsync()
    {
        var categories = await _bookRepository.GetCategoriesAsync();
        return ServiceResult<List<string>>.Ok(categories);
    }

    public async Task<ServiceResult<BookResponseDto>> GetBookByIdAsync(int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return ServiceResult<BookResponseDto>.NotFound("Book not found.");
        }

        return ServiceResult<BookResponseDto>.Ok(book.ToDto());
    }

    public async Task<ServiceResult<BookResponseDto>> CreateBookAsync(BookRequestDto request)
    {
        if (request.DiscountPrice.HasValue && request.DiscountPrice.Value > request.Price)
        {
            return ServiceResult<BookResponseDto>.BadRequest("Discount price cannot exceed price.");
        }

        var now = DateTime.UtcNow;
        var book = new Book
        {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Description = request.Description.Trim(),
            Category = request.Category.Trim(),
            Price = request.Price,
            DiscountPrice = request.DiscountPrice,
            Quantity = request.Quantity,
            ImageUrl = request.ImageUrl?.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        var created = await _bookRepository.AddAsync(book);
        return ServiceResult<BookResponseDto>.Created(created.ToDto(), "Book created successfully.");
    }

    public async Task<ServiceResult<BookResponseDto>> UpdateBookAsync(int bookId, BookRequestDto request)
    {
        if (request.DiscountPrice.HasValue && request.DiscountPrice.Value > request.Price)
        {
            return ServiceResult<BookResponseDto>.BadRequest("Discount price cannot exceed price.");
        }

        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return ServiceResult<BookResponseDto>.NotFound("Book not found.");
        }

        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Description = request.Description.Trim();
        book.Category = request.Category.Trim();
        book.Price = request.Price;
        book.DiscountPrice = request.DiscountPrice;
        book.Quantity = request.Quantity;
        book.ImageUrl = request.ImageUrl?.Trim();
        book.UpdatedAt = DateTime.UtcNow;

        await _bookRepository.UpdateAsync(book);
        return ServiceResult<BookResponseDto>.Ok(book.ToDto(), "Book updated successfully.");
    }

    public async Task<ServiceResult<string>> DeleteBookAsync(int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return ServiceResult<string>.NotFound("Book not found.");
        }

        await _bookRepository.DeleteAsync(book);
        return ServiceResult<string>.Ok("Book deleted successfully.", "Book deleted successfully.");
    }

    public async Task<ServiceResult<BookResponseDto>> UpdateStockAsync(int bookId, int quantityChange)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return ServiceResult<BookResponseDto>.NotFound("Book not found.");
        }

        if (book.Quantity + quantityChange < 0)
        {
            return ServiceResult<BookResponseDto>.BadRequest($"Insufficient stock for '{book.Title}'.");
        }

        book.Quantity += quantityChange;
        book.UpdatedAt = DateTime.UtcNow;
        await _bookRepository.UpdateAsync(book);

        return ServiceResult<BookResponseDto>.Ok(book.ToDto(), "Stock updated successfully.");
    }

    public Task<ServiceResult<List<BookResponseDto>>> ReserveStockAsync(BatchStockRequestDto request) =>
        AdjustBatchAsync(request, sign: -1, successMessage: "Stock reserved successfully.");

    public Task<ServiceResult<List<BookResponseDto>>> RestoreStockAsync(BatchStockRequestDto request) =>
        AdjustBatchAsync(request, sign: 1, successMessage: "Stock restored successfully.");

    private async Task<ServiceResult<List<BookResponseDto>>> AdjustBatchAsync(
        BatchStockRequestDto request,
        int sign,
        string successMessage)
    {
        if (request.Items.Count == 0)
        {
            return ServiceResult<List<BookResponseDto>>.BadRequest("At least one item is required.");
        }

        var adjustments = request.Items
            .GroupBy(i => i.BookId)
            .Select(g => (BookId: g.Key, QuantityDelta: sign * g.Sum(x => x.Quantity)))
            .ToList();

        var (success, error, updatedBooks) = await _bookRepository.AdjustStockBatchAsync(adjustments);
        if (!success)
        {
            return ServiceResult<List<BookResponseDto>>.BadRequest(error ?? "Stock adjustment failed.");
        }

        return ServiceResult<List<BookResponseDto>>.Ok(
            updatedBooks.Select(b => b.ToDto()).ToList(),
            successMessage);
    }
}
