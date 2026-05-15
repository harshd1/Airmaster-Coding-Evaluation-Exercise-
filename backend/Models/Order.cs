namespace Airmaster.OrderManagement.Api.Models;

public record OrderItem
{
    public Guid ProductId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public record Order
{
    public Guid OrderId { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    public DateTime OrderDate { get; init; } = DateTime.UtcNow;
    public string Status { get; init; } = "Pending";
    public decimal TotalAmount { get; init; }
    public IEnumerable<OrderItem> Items { get; init; } = Array.Empty<OrderItem>();
    public string PaymentStatus { get; init; } = "AwaitingPayment";
    public string ShippingStatus { get; init; } = "NotShipped";
}
