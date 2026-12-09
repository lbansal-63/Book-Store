using System.ComponentModel.DataAnnotations;

namespace BookStore.BillingService.Domain.Entities;

public class CartItem
{
    [Key]
    public int CartItemId { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
