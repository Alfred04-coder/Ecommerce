
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderNumber { get; set; } = null!;

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Range(0, double.MaxValue)]
        public decimal SubTotal { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DeliveryFee { get; set; }

        [Range(0, double.MaxValue)]
        public decimal GrandTotal { get; set; }

        [Range(0, double.MaxValue)]
        public decimal AmountPaid { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Balance { get; set; }

        public OrderStatus Status { get; set; }
            = OrderStatus.Pending;

        public PaymentStatus PaymentStatus { get; set; }
            = PaymentStatus.Unpaid;

        [Required]
        [StringLength(150)]
        public string DeliveryAddress { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string CustomerPhone { get; set; } = null!;

        [StringLength(500)]
        public string? Notes { get; set; }

        // Customer relationship
        [Required]
        public string CustomerId { get; set; } = null!;

        public ApplicationUser Customer { get; set; } = null!;

        // Order items
        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();

        // Payments
        public ICollection<Payment> Payments { get; set; }
            = new List<Payment>();
    }
}
