using System.ComponentModel.DataAnnotations;
namespace OrderProcessingAPI.DTOs
{
    public class CreateOrderItemRequestDTO
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        /// <summary>
        /// Cannot use required attribute for Quantity because it is an int and cannot be null.
        /// Instead, we use Range to ensure it is greater than 0.
        /// </summary>

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }

}
