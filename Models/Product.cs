 
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; } = null!;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public int QuantityInStock { get; set; }

        public byte[] ProductImage { get; set; } = null!;

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        // Foreign key
        public int CategoryId { get; set; }

        // Navigation property
        public Category Category { get; set; } = null!;

        // Navigation property
        public ICollection<OrderItem> OrderItems { get; set; }

            = new List<OrderItem>();

        public ICollection<CartItem> CartItems { get; set; }
    = new List<CartItem>();
    }
}