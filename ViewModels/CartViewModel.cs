namespace Ecommerce.ViewModels
{
    public class CartViewModel
    {
        public int CartId { get; set; }

        public string CustomerId { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public List<CartItemViewModel> CartItems { get; set; }
            = new List<CartItemViewModel>();

        public decimal GrandTotal
        {
            get { return CartItems.Sum(item => item.SubTotal); }
        }

        public int TotalItems
        {
            get { return CartItems.Sum(item => item.Quantity); }
        }
    }
}