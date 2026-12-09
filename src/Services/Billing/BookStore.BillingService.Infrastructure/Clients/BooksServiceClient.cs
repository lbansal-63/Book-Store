using System.Net.Http.Json;
using System.Text.Json;
using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Application.Interfaces;

namespace BookStore.BillingService.Infrastructure.Clients;

public class BooksServiceClient : IBooksServiceClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;

    public BooksServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<(bool Success, string? Error, ExternalBookDto? Book)> GetBookByIdAsync(int bookId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/books/{bookId}");
            var payload = await response.Content.ReadFromJsonAsync<ExternalApiResponse<ExternalBookDto>>(JsonOptions);

            if (!response.IsSuccessStatusCode || payload is null || !payload.Success || payload.Data is null)
            {
                return (false, payload?.Message ?? $"Book with ID {bookId} was not found.", null);
            }

            return (true, null, payload.Data);
        }
        catch (Exception)
        {
            return (false, "Unable to reach Books Service.", null);
        }
    }

    public Task<(bool Success, string? Error)> ReserveStockAsync(List<StockItemRequestDto> items) =>
        AdjustStockAsync("api/books/reserve-stock", items);

    public Task<(bool Success, string? Error)> RestoreStockAsync(List<StockItemRequestDto> items) =>
        AdjustStockAsync("api/books/restore-stock", items);

    private async Task<(bool Success, string? Error)> AdjustStockAsync(string endpoint, List<StockItemRequestDto> items)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, new BatchStockRequestDto { Items = items });
            var payload = await response.Content.ReadFromJsonAsync<ExternalApiResponse<List<ExternalBookDto>>>(JsonOptions);

            if (!response.IsSuccessStatusCode || payload is null || !payload.Success)
            {
                return (false, payload?.Message ?? "Books Service rejected the stock adjustment.");
            }

            return (true, null);
        }
        catch (Exception)
        {
            return (false, "Unable to reach Books Service for stock adjustment.");
        }
    }
}
