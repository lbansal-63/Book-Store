using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.BillingService.API.Controllers;

[Authorize]
[Route("api/billing/cart")]
[Tags("Shopping Cart")]
public class CartController : BaseBillingController
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>
    /// Get the logged-in user's cart items enriched with live title, price, and stock from Books Service.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CartResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCart()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<CartResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(await _cartService.GetCartAsync(userId));
    }

    /// <summary>
    /// Add a book to the cart or increment its quantity after checking stock in Books Service.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CartItemResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<CartItemResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CartItemResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<CartItemResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(await _cartService.AddToCartAsync(userId, request));
    }

    /// <summary>
    /// Update the quantity of a cart item.
    /// </summary>
    [HttpPut("{cartItemId:int}")]
    [ProducesResponseType(typeof(ApiResponse<CartItemResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CartItemResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<CartItemResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCartItem(int cartItemId, [FromBody] UpdateCartItemRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<CartItemResponseDto>.Fail("Invalid token."));
        }

        return FromServiceResult(await _cartService.UpdateCartItemAsync(userId, cartItemId, request));
    }

    /// <summary>
    /// Remove a single item from the cart.
    /// </summary>
    [HttpDelete("{cartItemId:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveCartItem(int cartItemId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<string>.Fail("Invalid token."));
        }

        return FromServiceResult(await _cartService.RemoveCartItemAsync(userId, cartItemId));
    }

    /// <summary>
    /// Clear all items from the logged-in user's cart.
    /// </summary>
    [HttpDelete("clear")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClearCart()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<string>.Fail("Invalid token."));
        }

        return FromServiceResult(await _cartService.ClearCartAsync(userId));
    }
}
