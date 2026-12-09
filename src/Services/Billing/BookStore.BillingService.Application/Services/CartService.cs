using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Application.Interfaces;
using BookStore.BillingService.Domain.Entities;
using BookStore.BillingService.Domain.Interfaces;

namespace BookStore.BillingService.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IBooksServiceClient _booksClient;

    public CartService(ICartRepository cartRepository, IBooksServiceClient booksClient)
    {
        _cartRepository = cartRepository;
        _booksClient = booksClient;
    }

    public async Task<ServiceResult<CartResponseDto>> GetCartAsync(int userId)
    {
        var items = await _cartRepository.GetByUserIdAsync(userId);
        if (items.Count == 0)
        {
            return ServiceResult<CartResponseDto>.Ok(new CartResponseDto(), "Cart is empty.");
        }

        // Fetch live book details in parallel once per distinct BookId.
        var bookTasks = items
            .Select(i => i.BookId)
            .Distinct()
            .ToDictionary(id => id, id => _booksClient.GetBookByIdAsync(id));

        await Task.WhenAll(bookTasks.Values);

        var enrichedItems = items.Select(item =>
        {
            var (_, _, book) = bookTasks[item.BookId].Result;
            return item.ToDto(book);
        }).ToList();

        var response = new CartResponseDto
        {
            Items = enrichedItems,
            TotalItems = enrichedItems.Sum(i => i.Quantity),
            TotalAmount = enrichedItems.Sum(i => i.SubTotal)
        };

        return ServiceResult<CartResponseDto>.Ok(response);
    }

    public async Task<ServiceResult<CartItemResponseDto>> AddToCartAsync(int userId, AddToCartRequestDto request)
    {
        var (ok, error, book) = await _booksClient.GetBookByIdAsync(request.BookId);
        if (!ok || book is null)
        {
            return ServiceResult<CartItemResponseDto>.BadRequest(error ?? $"Book with ID {request.BookId} was not found.");
        }

        var existing = await _cartRepository.GetByUserAndBookAsync(userId, request.BookId);
        var desiredQty = (existing?.Quantity ?? 0) + request.Quantity;

        if (book.Quantity < desiredQty)
        {
            return ServiceResult<CartItemResponseDto>.BadRequest(
                $"Insufficient stock for '{book.Title}'. Available: {book.Quantity}, requested total: {desiredQty}.");
        }

        var now = DateTime.UtcNow;
        if (existing is null)
        {
            var newItem = new CartItem
            {
                UserId = userId,
                BookId = request.BookId,
                Quantity = request.Quantity,
                CreatedAt = now,
                UpdatedAt = now
            };

            await _cartRepository.AddAsync(newItem);
            return ServiceResult<CartItemResponseDto>.Created(newItem.ToDto(book), "Book added to cart.");
        }

        existing.Quantity = desiredQty;
        existing.UpdatedAt = now;
        await _cartRepository.UpdateAsync(existing);

        return ServiceResult<CartItemResponseDto>.Ok(existing.ToDto(book), "Cart item quantity updated.");
    }

    public async Task<ServiceResult<CartItemResponseDto>> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemRequestDto request)
    {
        var item = await _cartRepository.GetByIdAsync(cartItemId);
        if (item is null || item.UserId != userId)
        {
            return ServiceResult<CartItemResponseDto>.NotFound("Cart item not found.");
        }

        var (ok, error, book) = await _booksClient.GetBookByIdAsync(item.BookId);
        if (!ok || book is null)
        {
            return ServiceResult<CartItemResponseDto>.BadRequest(error ?? $"Book with ID {item.BookId} is unavailable.");
        }

        if (book.Quantity < request.Quantity)
        {
            return ServiceResult<CartItemResponseDto>.BadRequest(
                $"Insufficient stock for '{book.Title}'. Available: {book.Quantity}.");
        }

        item.Quantity = request.Quantity;
        item.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.UpdateAsync(item);

        return ServiceResult<CartItemResponseDto>.Ok(item.ToDto(book), "Cart item updated.");
    }

    public async Task<ServiceResult<string>> RemoveCartItemAsync(int userId, int cartItemId)
    {
        var item = await _cartRepository.GetByIdAsync(cartItemId);
        if (item is null || item.UserId != userId)
        {
            return ServiceResult<string>.NotFound("Cart item not found.");
        }

        await _cartRepository.DeleteAsync(item);
        return ServiceResult<string>.Ok("Removed", "Cart item removed.");
    }

    public async Task<ServiceResult<string>> ClearCartAsync(int userId)
    {
        await _cartRepository.ClearUserCartAsync(userId);
        return ServiceResult<string>.Ok("Cleared", "Cart cleared.");
    }
}
