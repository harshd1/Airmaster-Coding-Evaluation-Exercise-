using Airmaster.OrderManagement.Api.Models;

namespace Airmaster.OrderManagement.Api.Services;

public interface IPaymentService
{
    Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request);
}
