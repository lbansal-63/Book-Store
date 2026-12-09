using BookStore.BillingService.Application.DTOs;

namespace BookStore.BillingService.Application.Interfaces;

public interface IUserServiceClient
{
    Task<(bool Success, string? Error, ExternalAddressDto? Address)> ValidateAddressAsync(int addressId);
}
