namespace BookStore.BillingService.Domain.Enums;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}

public enum PaymentMethod
{
    Card,
    UPI,
    COD
}

public enum PaymentStatus
{
    Pending,
    Success,
    Failed,
    Refunded
}
