using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;

namespace BookStore.BillingService.Application.Interfaces;

public interface IOrderService
{
    Task<ServiceResult<OrderResponseDto>> CheckoutAsync(int userId, CheckoutRequestDto request);
    Task<ServiceResult<List<OrderResponseDto>>> GetOrdersAsync(int userId);
    Task<ServiceResult<OrderResponseDto>> GetOrderByIdAsync(int userId, int orderId);
    Task<ServiceResult<OrderResponseDto>> CancelOrderAsync(int userId, int orderId);
}
