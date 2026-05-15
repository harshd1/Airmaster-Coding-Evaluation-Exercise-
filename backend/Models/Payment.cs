namespace Airmaster.OrderManagement.Api.Models;

public record PaymentRequest
{
    public Guid OrderId { get; init; }
    public string Provider { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "USD";
}

public record PaymentResult
{
    public Guid PaymentId { get; init; } = Guid.NewGuid();
    public Guid OrderId { get; init; }
    public string Provider { get; init; } = string.Empty;
    public string Status { get; init; } = "Failed";
    public decimal Amount { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
