namespace OrderProcessingAPI.Services.Delivery
{
    public class ExpressDeliveryCalculator
    {
        public bool IsApplicable(string DeliveryMethod)
        {
            return DeliveryMethod.Equals("Express", StringComparison.OrdinalIgnoreCase);
        }
        public decimal CalculateDeliveryCharge(decimal orderAmount)
        {
            return 100;
        }
    }
}
