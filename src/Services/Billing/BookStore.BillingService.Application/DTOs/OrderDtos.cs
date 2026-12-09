using System.ComponentModel.DataAnnotations;
using BookStore.BillingService.Domain.Enums;

namespace BookStore.BillingService.Application.DTOs;

public class CheckoutRequestDto
{
    [Range(1, int.MaxValue)]
    public int AddressId { get; set; }

    [Required]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Card;

    /// <summary>
    /// Optional list of CartItemIds to checkout. If omitted or empty, all items in the user's cart are ordered.
    /// </summary>
    public List<int>? CartItemIds { get; set; }
}

public class OrderItemResponseDto
{
    public int OrderItemId { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}

public class OrderResponseDto
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public int AddressId { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<OrderItemResponseDto> Items { get; set; } = new();
    public PaymentResponseDto? Payment { get; set; }
}
