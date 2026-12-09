using BookStore.BillingService.Application.DTOs;

namespace BookStore.BillingService.Application.Interfaces;

public interface IBooksServiceClient
{
    Task<(bool Success, string? Error, ExternalBookDto? Book)> GetBookByIdAsync(int bookId);
    Task<(bool Success, string? Error)> ReserveStockAsync(List<StockItemRequestDto> items);
    Task<(bool Success, string? Error)> RestoreStockAsync(List<StockItemRequestDto> items);
}
