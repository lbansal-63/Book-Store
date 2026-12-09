using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.BillingService.API.Controllers;

[Authorize]
[Route("api/billing/payments")]
[Tags("Payments")]
public class PaymentsController : BaseBillingController
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>
    /// Record or simulate payment for a pending/COD order.
    /// </summary>
    [HttpPost("process")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<PaymentResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(await _paymentService.ProcessPaymentAsync(userId, request));
    }

    /// <summary>
    /// Get payment status and details for a specific order.
    /// </summary>
    [HttpGet("order/{orderId:int}")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentByOrderId(int orderId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<PaymentResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(await _paymentService.GetPaymentByOrderIdAsync(userId, orderId));
    }
}
