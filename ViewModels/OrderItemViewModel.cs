
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.ViewModels
{
    public class OrderItemViewModel
    {
        public int OrderItemId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public byte[]? ProductImage { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice
        {
            get { return Quantity * UnitPrice; }
        }
    }
}
