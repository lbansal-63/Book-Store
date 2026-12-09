using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.BillingService.API.Controllers;

[Authorize]
[Route("api/billing/orders")]
[Tags("Orders")]
public class OrdersController : BaseBillingController
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Checkout cart (all items or selected CartItemIds), validate address, reserve stock, create order and payment.
    /// </summary>
    [HttpPost("checkout")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<OrderResponseDto>.Fail("Invalid token."));
        }

        var result = await _orderService.CheckoutAsync(userId, request);
        if (result.StatusCode == StatusCodes.Status201Created && result.Response.Data is not null)
        {
            return CreatedAtAction(nameof(GetOrderById), new { orderId = result.Response.Data.OrderId }, result.Response);
        }

        return FromServiceResult(result);
    }

    /// <summary>
    /// List the logged-in user's order history.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<OrderResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<List<OrderResponseDto>>.Fail("Invalid token."));
        }

        return FromServiceResult(await _orderService.GetOrdersAsync(userId));
    }

    /// <summary>
    /// Get details for a single order by OrderId.
    /// </summary>
    [HttpGet("{orderId:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(int orderId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<OrderResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(await _orderService.GetOrderByIdAsync(userId, orderId));
    }

    /// <summary>
    /// Cancel an order and restore stock in Books Service.
    /// </summary>
    [HttpPost("{orderId:int}/cancel")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelOrder(int orderId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<OrderResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(await _orderService.CancelOrderAsync(userId, orderId));
    }
}
