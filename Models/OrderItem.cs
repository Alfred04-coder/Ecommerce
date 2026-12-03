
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }

        // Order relationship
        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;

        // Product relationship
        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;
    }
}
