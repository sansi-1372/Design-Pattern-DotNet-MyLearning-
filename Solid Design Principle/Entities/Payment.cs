using OrderProcessingAPI.Enums;

namespace OrderProcessingAPI.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus Status { get; set; }
        public string? TransactionId { get; set; }
        //Nullable for COD
        public DateTime? PaymentDate { get; set; }
        //COD orders may not have a payment date until the payment is made
        public Order Order { get; set; } = null!;
    }
}
