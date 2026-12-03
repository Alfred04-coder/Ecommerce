
using System.ComponentModel.DataAnnotations;
using Ecommerce.Models;

namespace Ecommerce.ViewModels
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }

        public string? OrderNumber { get; set; }

        public DateTime OrderDate { get; set; }

        // Customer delivery information

        [Required(ErrorMessage = "Delivery address is required.")]
        [StringLength(150)]
        public string DeliveryAddress { get; set; } = null!;

        [Required(ErrorMessage = "Customer phone number is required.")]
        [StringLength(20)]
        public string CustomerPhone { get; set; } = null!;

        [StringLength(500)]
        public string? Notes { get; set; }

        // Order calculations

        public decimal SubTotal { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal GrandTotal { get; set; }

        public decimal AmountPaid { get; set; }

        public decimal Balance { get; set; }

        // Order and payment status

        public OrderStatus Status { get; set; }

        public PaymentStatus PaymentStatus { get; set; }

        // Products in the order

        public List<OrderItemViewModel> OrderItems { get; set; }
            = new List<OrderItemViewModel>();
    }
}
