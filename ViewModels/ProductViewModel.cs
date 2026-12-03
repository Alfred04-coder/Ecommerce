
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(150)]
        public string ProductName { get; set; } = null!;

        // Used when displaying products, not when adding them
        public string? CategoryName { get; set; }

        public string? Description { get; set; }

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int QuantityInStock { get; set; }

        public byte[]? ProductImage { get; set; }

        public IFormFile? ImageFile { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; }
    }
}
