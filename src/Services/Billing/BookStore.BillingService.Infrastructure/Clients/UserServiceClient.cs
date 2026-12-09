using System.Net.Http.Json;
using System.Text.Json;
using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Application.Interfaces;

namespace BookStore.BillingService.Infrastructure.Clients;

public class UserServiceClient : IUserServiceClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;

    public UserServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<(bool Success, string? Error, ExternalAddressDto? Address)> ValidateAddressAsync(int addressId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/user/addresses/{addressId}");
            var payload = await response.Content.ReadFromJsonAsync<ExternalApiResponse<ExternalAddressDto>>(JsonOptions);

            if (!response.IsSuccessStatusCode || payload is null || !payload.Success || payload.Data is null)
            {
                return (false, payload?.Message ?? "Delivery address not found for this user.", null);
            }

            return (true, null, payload.Data);
        }
        catch (Exception)
        {
            return (false, "Unable to reach User Service to validate the delivery address.", null);
        }
    }
}
