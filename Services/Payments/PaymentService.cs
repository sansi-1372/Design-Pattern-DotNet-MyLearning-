using OrderProcessingAPI.Enums;
using OrderProcessingAPI.Entities;
using OrderProcessingAPI.Exceptions;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Repositories;

namespace OrderProcessingAPI.Services.Payments
{
    public class PaymentService : IPaymentService
    {
        private readonly IEnumerable<IPaymentProcessor> _paymentProcessors;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IUnitOfWork _unitOfWork;
        public PaymentService(
            IEnumerable<IPaymentProcessor> paymentProcessors, 
            IPaymentRepository paymentRepository, 
            IUnitOfWork unitOfWork)
        {
            _paymentProcessors = paymentProcessors;
            _paymentRepository = paymentRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Payment> ProcessPaymentAsync(int orderId, decimal amount, PaymentMethod paymentMethod)
        {
            //Find the processor that supports the requested payment method.
            var paymentProcessor = _paymentProcessors.FirstOrDefault(p => p.Supports(paymentMethod));
            if (paymentProcessor == null)
            {
                throw new BusinessRuleException($"Payment method '{paymentMethod}' is not supported");
            }
            //Process payment with the result returned by the payment processor.
            PaymentResult paymentResult = await paymentProcessor.ProcessPaymentAsync(amount);

            //Craete the payment entity from the result returned by the payment processor
            var payment = new Payment
            {
                OrderId = orderId,
                Amount = amount,
                PaymentMethod = paymentMethod,
                Status = paymentResult.Status,
                TransactionId = paymentResult.TransactionId,

                //Payment Date is there when the payment is completed.
                PaymentDate = paymentResult.Status == PaymentStatus.Success ? DateTime.UtcNow : null
            };
            //Add the payment to DbContext through payment repository/
            //Saved changes will be called UnitOfWork from the coordinating order workflow.
            await _paymentRepository.AddAsync(payment);
            await _unitOfWork.SaveChangesAsync();
            return payment;
        }
    }
}
