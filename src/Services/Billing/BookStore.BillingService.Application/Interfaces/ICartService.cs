using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;

namespace BookStore.BillingService.Application.Interfaces;

public interface ICartService
{
    Task<ServiceResult<CartResponseDto>> GetCartAsync(int userId);
    Task<ServiceResult<CartItemResponseDto>> AddToCartAsync(int userId, AddToCartRequestDto request);
    Task<ServiceResult<CartItemResponseDto>> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemRequestDto request);
    Task<ServiceResult<string>> RemoveCartItemAsync(int userId, int cartItemId);
    Task<ServiceResult<string>> ClearCartAsync(int userId);
}
