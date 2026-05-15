using Airmaster.OrderManagement.Api.Models;

namespace Airmaster.OrderManagement.Api.Services;

public class OrderService : IOrderService
{
    private readonly List<Order> _orders = new();

    public IEnumerable<Order> GetOrders() => _orders;

    public Order? GetOrder(Guid orderId) => _orders.FirstOrDefault(o => o.OrderId == orderId);

    public Order CreateOrder(Order order)
    {
        _orders.Add(order);
        return order;
    }

    public Order? UpdateOrderStatus(Guid orderId, string status)
    {
        var order = GetOrder(orderId);
        if (order is null) return null;
        var updated = order with { Status = status };
        _orders.Remove(order);
        _orders.Add(updated);
        return updated;
    }
}
