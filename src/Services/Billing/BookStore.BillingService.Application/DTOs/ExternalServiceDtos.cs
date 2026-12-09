namespace BookStore.BillingService.Application.DTOs;

public class ExternalApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}

public class ExternalAddressDto
{
    public int AddressId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}

public class ExternalBookDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
}

public class StockItemRequestDto
{
    public int BookId { get; set; }
    public int Quantity { get; set; }
}

public class BatchStockRequestDto
{
    public List<StockItemRequestDto> Items { get; set; } = new();
}
