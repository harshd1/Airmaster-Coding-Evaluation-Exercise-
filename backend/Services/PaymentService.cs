using Airmaster.OrderManagement.Api.Models;
using Polly;

namespace Airmaster.OrderManagement.Api.Services;

public class PaymentService : IPaymentService
{
    private static readonly AsyncPolicy<PaymentResult> RetryPolicy = Policy<PaymentResult>
        .Handle<Exception>()
        .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

    public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
    {
        return await RetryPolicy.ExecuteAsync(async () =>
        {
            await Task.Delay(100);
            var success = new Random().NextDouble() > 0.1;
            return success
                ? new PaymentResult
                {
                    OrderId = request.OrderId,
                    Provider = request.Provider,
                    Status = "Succeeded",
                    Amount = request.Amount
                }
                : throw new InvalidOperationException("Payment provider error");
        });
    }
}
