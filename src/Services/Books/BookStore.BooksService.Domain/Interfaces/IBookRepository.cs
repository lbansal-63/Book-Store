using BookStore.BooksService.Domain.Entities;

namespace BookStore.BooksService.Domain.Interfaces;

public interface IBookRepository
{
    Task<(List<Book> Items, int TotalCount)> GetPagedAsync(
        string? search,
        string? category,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortBy,
        int page,
        int pageSize);

    Task<List<string>> GetCategoriesAsync();

    Task<Book?> GetByIdAsync(int bookId);

    Task<Book> AddAsync(Book book);

    Task UpdateAsync(Book book);

    Task DeleteAsync(Book book);

    Task<bool> ExistsAsync(int bookId);

    /// <summary>
    /// Atomically applies stock deltas for multiple books inside a database transaction.
    /// </summary>
    Task<(bool Success, string? Error, List<Book> UpdatedBooks)> AdjustStockBatchAsync(
        IReadOnlyList<(int BookId, int QuantityDelta)> adjustments);
}
