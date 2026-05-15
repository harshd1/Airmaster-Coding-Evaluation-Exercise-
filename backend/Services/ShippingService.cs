using Airmaster.OrderManagement.Api.Models;

namespace Airmaster.OrderManagement.Api.Services;

public class ShippingService : IShippingService
{
    private readonly List<ShippingStatus> _statuses = new();

    public Task<ShippingStatus> CreateShippingAsync(Guid orderId)
    {
        var status = new ShippingStatus
        {
            OrderId = orderId,
            Carrier = "FedEx",
            TrackingNumber = $"FDX-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}",
            Status = "Shipped",
            EstimatedDelivery = DateTime.UtcNow.AddDays(5)
        };
        _statuses.Add(status);
        return Task.FromResult(status);
    }

    public ShippingStatus? GetShippingStatus(Guid orderId) => _statuses.FirstOrDefault(s => s.OrderId == orderId);
}
