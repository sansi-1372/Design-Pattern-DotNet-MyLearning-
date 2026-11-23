using OrderProcessingAPI.Enums;
using OrderProcessingAPI.Models;
namespace OrderProcessingAPI.Services.Payments
{
    public class CodPaymentProcessor : IPaymentProcessor
    {
        public bool Supports(PaymentMethod paymentMethod)
        {
            return paymentMethod == PaymentMethod.COD;
        }
        public Task<PaymentResult> ProcessPaymentAsync(decimal amount)
        {
            //COD must show payment pending
            var result = new PaymentResult
            {
                Status = PaymentStatus.Pending,
                TransactionId = null,
                Message = "COD order accepted. Payment Pending."
            };
            return Task.FromResult(result);
        }

    }
}
