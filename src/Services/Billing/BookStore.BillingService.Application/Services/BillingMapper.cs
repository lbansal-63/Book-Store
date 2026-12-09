using BookStore.BillingService.Application.DTOs;
using BookStore.BillingService.Domain.Entities;

namespace BookStore.BillingService.Application.Services;

internal static class BillingMapper
{
    public static CartItemResponseDto ToDto(this CartItem item, ExternalBookDto? book)
    {
        var unitPrice = book is null ? 0m : book.DiscountPrice ?? book.Price;

        return new CartItemResponseDto
        {
            CartItemId = item.CartItemId,
            BookId = item.BookId,
            BookTitle = book?.Title ?? "Unavailable",
            Author = book?.Author ?? string.Empty,
            ImageUrl = book?.ImageUrl,
            UnitPrice = unitPrice,
            AvailableStock = book?.Quantity ?? 0,
            Quantity = item.Quantity,
            SubTotal = unitPrice * item.Quantity,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt
        };
    }

    public static OrderResponseDto ToDto(this Order order) =>
        new()
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            AddressId = order.AddressId,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Items = order.Items.Select(i => new OrderItemResponseDto
            {
                OrderItemId = i.OrderItemId,
                BookId = i.BookId,
                BookTitle = i.BookTitle,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                SubTotal = i.SubTotal
            }).ToList(),
            Payment = order.Payment?.ToDto()
        };

    public static PaymentResponseDto ToDto(this Payment payment) =>
        new()
        {
            PaymentId = payment.PaymentId,
            OrderId = payment.OrderId,
            UserId = payment.UserId,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            TransactionId = payment.TransactionId,
            Status = payment.Status,
            PaidAt = payment.PaidAt
        };
}
