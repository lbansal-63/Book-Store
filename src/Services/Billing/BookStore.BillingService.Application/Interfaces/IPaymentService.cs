using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;

namespace BookStore.BillingService.Application.Interfaces;

public interface IPaymentService
{
    Task<ServiceResult<PaymentResponseDto>> ProcessPaymentAsync(int userId, ProcessPaymentRequestDto request);
    Task<ServiceResult<PaymentResponseDto>> GetPaymentByOrderIdAsync(int userId, int orderId);
}
