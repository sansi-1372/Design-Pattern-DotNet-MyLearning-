namespace OrderProcessingAPI.Services.Delivery
{
    public class SameDayDelivery : IDeliveryChargeCalculator
    {
        public bool IsApplicable(string DeliveryMethod)
        {
            return DeliveryMethod.Equals("SameDay", StringComparison.OrdinalIgnoreCase);
        }
        public decimal CalculateDeliveryCharge(decimal orderAmount)
        {
            return 200;
        }
    }
}
