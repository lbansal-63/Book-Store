using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BookStore.BillingService.Domain.Enums;

namespace BookStore.BillingService.Domain.Entities;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public int AddressId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = new();

    public Payment? Payment { get; set; }
}
