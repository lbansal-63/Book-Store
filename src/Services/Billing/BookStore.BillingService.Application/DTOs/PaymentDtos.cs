using System.ComponentModel.DataAnnotations;
using BookStore.BillingService.Domain.Enums;

namespace BookStore.BillingService.Application.DTOs;

public class ProcessPaymentRequestDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; set; }

    public PaymentMethod? PaymentMethod { get; set; }

    /// <summary>
    /// Simulated payment outcome (defaults to true). Set false to test failed-payment handling.
    /// </summary>
    public bool SimulateSuccess { get; set; } = true;
}

public class PaymentResponseDto
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public DateTime? PaidAt { get; set; }
}
