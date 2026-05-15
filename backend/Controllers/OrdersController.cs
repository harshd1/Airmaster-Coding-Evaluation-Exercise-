using Airmaster.OrderManagement.Api.Models;
using Airmaster.OrderManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airmaster.OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly IShippingService _shippingService;
    private readonly IAnalyticsService _analyticsService;

    public OrdersController(
        IOrderService orderService,
        IPaymentService paymentService,
        IShippingService shippingService,
        IAnalyticsService analyticsService)
    {
        _orderService = orderService;
        _paymentService = paymentService;
        _shippingService = shippingService;
        _analyticsService = analyticsService;
    }

    [HttpGet]
    public IActionResult GetOrders() => Ok(_orderService.GetOrders());

    [HttpGet("{id}")]
    public IActionResult GetOrder(Guid id)
    {
        var order = _orderService.GetOrder(id);
        return order is not null ? Ok(order) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] Order order)
    {
        var created = _orderService.CreateOrder(order);
        _analyticsService.TrackEvent("OrderCreated", new Dictionary<string, string>
        {
            ["OrderId"] = created.OrderId.ToString(),
            ["TotalAmount"] = created.TotalAmount.ToString("F2")
        });
        var paymentResult = await _paymentService.ProcessPaymentAsync(new PaymentRequest
        {
            OrderId = created.OrderId,
            Provider = "Stripe",
            Amount = created.TotalAmount
        });

        var status = paymentResult.Status == "Succeeded" ? "Processing" : "PaymentFailed";
        _orderService.UpdateOrderStatus(created.OrderId, status);

        if (paymentResult.Status == "Succeeded")
        {
            await _shippingService.CreateShippingAsync(created.OrderId);
            _analyticsService.TrackEvent("OrderPaymentSucceeded", new Dictionary<string, string> { ["OrderId"] = created.OrderId.ToString() });
        }

        return CreatedAtAction(nameof(GetOrder), new { id = created.OrderId }, new { order = created, payment = paymentResult });
    }
}
