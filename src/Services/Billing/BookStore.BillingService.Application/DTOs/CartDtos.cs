using System.ComponentModel.DataAnnotations;

namespace BookStore.BillingService.Application.DTOs;

public class AddToCartRequestDto
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemRequestDto
{
    [Range(1, 100)]
    public int Quantity { get; set; }
}

public class CartItemResponseDto
{
    public int CartItemId { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int AvailableStock { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CartResponseDto
{
    public List<CartItemResponseDto> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public decimal TotalAmount { get; set; }
}
