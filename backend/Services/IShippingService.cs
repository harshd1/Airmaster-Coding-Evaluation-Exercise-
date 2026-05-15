using Airmaster.OrderManagement.Api.Models;

namespace Airmaster.OrderManagement.Api.Services;

public interface IShippingService
{
    Task<ShippingStatus> CreateShippingAsync(Guid orderId);
    ShippingStatus? GetShippingStatus(Guid orderId);
}
