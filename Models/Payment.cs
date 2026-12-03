using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }
            = DateTime.UtcNow;

        public PaymentMethod Method { get; set; }

        public PaymentStatus Status { get; set; }
            = PaymentStatus.Unpaid;

        [StringLength(100)]
        public string? TransactionReference { get; set; }

        // Order foreign key
        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;
    }
}