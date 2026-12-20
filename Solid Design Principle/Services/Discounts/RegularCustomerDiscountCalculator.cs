using OrderProcessingAPI.Enums;
namespace OrderProcessingAPI.Services.Discounts
{
    public class RegularCustomerDiscountCalculator : IDiscountCalculator
    {
        public bool IsApplicable(CustomerType customerType)
        {
            return customerType == CustomerType.Regular;
        }
        public decimal CalculateDiscount(decimal orderTotal)
        {
            // Regular customers get a 0% discount
            return 0;
        }
    }
}
