using System.ComponentModel.DataAnnotations;

namespace Ecommerce.ViewModels
{
    public class CartItemViewModel
    {
        public int CartItemId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public string? Description { get; set; }

        public byte[]? ProductImage { get; set; }

        public IFormFile? ImageFile { get; set; }

        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public decimal SubTotal
        {
            get { return Price * Quantity; }
        }
    }
}