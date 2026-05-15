using Airmaster.OrderManagement.Api.Models;

namespace Airmaster.OrderManagement.Api.Services;

public interface IOrderService
{
    IEnumerable<Order> GetOrders();
    Order? GetOrder(Guid orderId);
    Order CreateOrder(Order order);
    Order? UpdateOrderStatus(Guid orderId, string status);
}
