using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        // Cart this item belongs to
        [Required]
        public int CartId { get; set; }

        [ForeignKey(nameof(CartId))]
        public Cart Cart { get; set; } = null!;

        // Product added to the cart
        [Required]
        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; } = null!;

        // Number of products selected
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}