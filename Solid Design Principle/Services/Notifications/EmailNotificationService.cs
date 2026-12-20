using OrderProcessingAPI.Entities;

namespace OrderProcessingAPI.Services.Notifications
{
    public class EmailNotificationService : INotificationService
    {
        public Task SendOrderConfirmationAsync(Customer customer, Order order)
        {
            Console.WriteLine(
                $"Email: Order confirmation sent to {customer.Email}." +
                $"Order Id : {order.Id}," +
                $"Total Amount: {order.TotalAmount}");

            return Task.CompletedTask;
        }
    }
}
