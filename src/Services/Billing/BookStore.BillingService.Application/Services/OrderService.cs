using BookStore.BillingService.Application.Common;
using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Application.Interfaces;
using BookStore.BillingService.Domain.Entities;
using BookStore.BillingService.Domain.Enums;
using BookStore.BillingService.Domain.Interfaces;

namespace BookStore.BillingService.Application.Services;

public class OrderService : IOrderService
{
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUserServiceClient _userClient;
    private readonly IBooksServiceClient _booksClient;

    public OrderService(
        ICartRepository cartRepository,
        IOrderRepository orderRepository,
        IUserServiceClient userClient,
        IBooksServiceClient booksClient)
    {
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
        _userClient = userClient;
        _booksClient = booksClient;
    }

    public async Task<ServiceResult<OrderResponseDto>> CheckoutAsync(int userId, CheckoutRequestDto request)
    {
        var allCartItems = await _cartRepository.GetByUserIdAsync(userId);
        if (allCartItems.Count == 0)
        {
            return ServiceResult<OrderResponseDto>.BadRequest("Your cart is empty.");
        }

        var selectedItems = ResolveCheckoutItems(allCartItems, request.CartItemIds, out var selectionError);
        if (selectionError is not null)
        {
            return ServiceResult<OrderResponseDto>.BadRequest(selectionError);
        }

        // 1. Validate Address via User Service
        var (addressOk, addressError, address) = await _userClient.ValidateAddressAsync(request.AddressId);
        if (!addressOk || address is null)
        {
            return ServiceResult<OrderResponseDto>.BadRequest(addressError ?? "Invalid delivery address.");
        }

        // 2. Verify Book & Price via Books Service (never trust client-sent prices)
        var orderItems = new List<OrderItem>();
        var stockItems = new List<StockItemRequestDto>();

        foreach (var cartItem in selectedItems)
        {
            var (bookOk, bookError, book) = await _booksClient.GetBookByIdAsync(cartItem.BookId);
            if (!bookOk || book is null)
            {
                return ServiceResult<OrderResponseDto>.BadRequest(bookError ?? $"Book with ID {cartItem.BookId} was not found.");
            }

            if (book.Quantity < cartItem.Quantity)
            {
                return ServiceResult<OrderResponseDto>.BadRequest(
                    $"Insufficient stock for '{book.Title}'. Available: {book.Quantity}, requested: {cartItem.Quantity}.");
            }

            var unitPrice = book.DiscountPrice ?? book.Price;
            orderItems.Add(new OrderItem
            {
                BookId = book.BookId,
                BookTitle = book.Title,
                UnitPrice = unitPrice,
                Quantity = cartItem.Quantity,
                SubTotal = unitPrice * cartItem.Quantity
            });

            stockItems.Add(new StockItemRequestDto
            {
                BookId = book.BookId,
                Quantity = cartItem.Quantity
            });
        }

        // 3. Reserve Stock via Books Service
        var (reserveOk, reserveError) = await _booksClient.ReserveStockAsync(stockItems);
        if (!reserveOk)
        {
            return ServiceResult<OrderResponseDto>.BadRequest(reserveError ?? "Unable to reserve stock.");
        }

        // 4. Save Order + OrderItems + Payment and clear checked-out cart items (rollback stock on failure)
        var now = DateTime.UtcNow;
        var totalAmount = orderItems.Sum(i => i.SubTotal);
        var isCod = request.PaymentMethod == PaymentMethod.COD;

        var order = new Order
        {
            UserId = userId,
            AddressId = address.AddressId,
            TotalAmount = totalAmount,
            Status = OrderStatus.Confirmed,
            CreatedAt = now,
            UpdatedAt = now,
            Items = orderItems,
            Payment = new Payment
            {
                UserId = userId,
                Amount = totalAmount,
                PaymentMethod = request.PaymentMethod,
                TransactionId = GenerateTransactionId(isCod ? "COD" : "TXN"),
                Status = isCod ? PaymentStatus.Pending : PaymentStatus.Success,
                PaidAt = isCod ? null : now
            }
        };

        try
        {
            await _orderRepository.AddAsync(order);
            await _cartRepository.DeleteRangeAsync(selectedItems);
        }
        catch (Exception)
        {
            // Compensating rollback in Books Service if persisting the order fails
            await _booksClient.RestoreStockAsync(stockItems);
            return ServiceResult<OrderResponseDto>.Fail(500, "Failed to place order. Stock reservation was rolled back.");
        }

        return ServiceResult<OrderResponseDto>.Created(order.ToDto(), "Order placed successfully.");
    }

    public async Task<ServiceResult<List<OrderResponseDto>>> GetOrdersAsync(int userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);
        return ServiceResult<List<OrderResponseDto>>.Ok(orders.Select(o => o.ToDto()).ToList());
    }

    public async Task<ServiceResult<OrderResponseDto>> GetOrderByIdAsync(int userId, int orderId)
    {
        var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);
        if (order is null || order.UserId != userId)
        {
            return ServiceResult<OrderResponseDto>.NotFound("Order not found.");
        }

        return ServiceResult<OrderResponseDto>.Ok(order.ToDto());
    }

    public async Task<ServiceResult<OrderResponseDto>> CancelOrderAsync(int userId, int orderId)
    {
        var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);
        if (order is null || order.UserId != userId)
        {
            return ServiceResult<OrderResponseDto>.NotFound("Order not found.");
        }

        if (order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
        {
            return ServiceResult<OrderResponseDto>.BadRequest($"Order cannot be cancelled when status is '{order.Status}'.");
        }

        var stockItems = order.Items
            .Select(i => new StockItemRequestDto { BookId = i.BookId, Quantity = i.Quantity })
            .ToList();

        var (restoreOk, restoreError) = await _booksClient.RestoreStockAsync(stockItems);
        if (!restoreOk)
        {
            return ServiceResult<OrderResponseDto>.BadRequest(restoreError ?? "Unable to restore stock for cancelled order.");
        }

        var now = DateTime.UtcNow;
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = now;

        if (order.Payment is not null)
        {
            order.Payment.Status = order.Payment.Status == PaymentStatus.Success
                ? PaymentStatus.Refunded
                : PaymentStatus.Failed;
        }

        await _orderRepository.UpdateAsync(order);
        return ServiceResult<OrderResponseDto>.Ok(order.ToDto(), "Order cancelled and stock restored.");
    }

    private static List<CartItem> ResolveCheckoutItems(
        List<CartItem> allCartItems,
        List<int>? requestedIds,
        out string? error)
    {
        error = null;
        if (requestedIds is null || requestedIds.Count == 0)
        {
            return allCartItems;
        }

        var idSet = requestedIds.Distinct().ToHashSet();
        var selected = allCartItems.Where(c => idSet.Contains(c.CartItemId)).ToList();

        if (selected.Count != idSet.Count)
        {
            error = "One or more selected cart items were not found in your cart.";
        }

        return selected;
    }

    private static string GenerateTransactionId(string prefix) =>
        $"{prefix}-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
}
