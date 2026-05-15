namespace Airmaster.OrderManagement.Api.Models;

public record ShippingStatus
{
    public Guid ShippingId { get; init; } = Guid.NewGuid();
    public Guid OrderId { get; init; }
    public string Carrier { get; init; } = string.Empty;
    public string TrackingNumber { get; init; } = string.Empty;
    public string Status { get; init; } = "Pending";
    public DateTime EstimatedDelivery { get; init; } = DateTime.UtcNow.AddDays(5);
}
