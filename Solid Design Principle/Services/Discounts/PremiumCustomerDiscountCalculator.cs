using OrderProcessingAPI.Enums;

namespace OrderProcessingAPI.Services.Discounts
{
    public class PremiumCustomerDiscountCalculator
    {
        public bool IsApplicable(CustomerType customerType)
        {
            return customerType == CustomerType.Premium;
        }
        public decimal CalculateDiscount(decimal orderTotal)
        {
            // Premium customers get a 10% discount
            return Math.Round(orderTotal * 0.10m, 2);
        }
    }
}
