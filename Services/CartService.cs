
using Ecommerce.Data;
using Ecommerce.Models;
using Ecommerce.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Services
{
    public class CartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get the customer's existing cart or create a new one
        private Cart GetOrCreateCart(string customerId)
        {
            Cart? cart = _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = customerId,
                    CreatedAt = DateTime.Now
                };

                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            return cart;
        }

        // 1. Add product to cart
        public bool AddToCart(string customerId, int productId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(customerId) || quantity <= 0)
                return false;

            Product? product = _context.Products
                .FirstOrDefault(p => p.ProductId == productId);

            if (product == null || !product.IsAvailable ||
                product.QuantityInStock < quantity)
                return false;

            Cart cart = GetOrCreateCart(customerId);

            CartItem? cartItem = _context.CartItems
                .FirstOrDefault(ci =>
                    ci.CartId == cart.CartId &&
                    ci.ProductId == productId);

            if (cartItem != null)
            {
                int newQuantity = cartItem.Quantity + quantity;

                if (newQuantity > product.QuantityInStock)
                    return false;

                cartItem.Quantity = newQuantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = quantity
                };

                _context.CartItems.Add(cartItem);
            }

            cart.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            return true;
        }

        // 2. Get customer's cart
        public CartViewModel? GetCart(string customerId)
        {
            var cart = _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (cart == null)
                return null;

            return new CartViewModel
            {
                CartId = cart.CartId,
                CustomerId = cart.CustomerId,
                CreatedAt = cart.CreatedAt,
                UpdatedAt = cart.UpdatedAt,

                CartItems = cart.CartItems.Select(item => new CartItemViewModel
                {
                    CartItemId = item.CartItemId,
                    ProductId = item.ProductId,
                    ProductName = item.Product.ProductName,
                    Description = item.Product.Description,
                    ProductImage = item.Product.ProductImage,
                    Price = item.Product.Price,
                    Quantity = item.Quantity
                }).ToList()
            };
        }

        // 3. Update cart item quantity
        public bool UpdateCartItem(
            string customerId,
            int cartItemId,
            int quantity)
        {
            if (quantity <= 0)
                return false;

            CartItem? cartItem = _context.CartItems
                .Include(ci => ci.Product)
                .Include(ci => ci.Cart)
                .FirstOrDefault(ci =>
                    ci.CartItemId == cartItemId &&
                    ci.Cart.CustomerId == customerId);

            if (cartItem == null)
                return false;

            if (quantity > cartItem.Product.QuantityInStock ||
                !cartItem.Product.IsAvailable)
                return false;

            cartItem.Quantity = quantity;
            cartItem.Cart.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            return true;
        }

        // 4. Remove a product from cart
        public bool RemoveCartItem(string customerId, int cartItemId)
        {
            CartItem? cartItem = _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefault(ci =>
                    ci.CartItemId == cartItemId &&
                    ci.Cart.CustomerId == customerId);

            if (cartItem == null)
                return false;

            cartItem.Cart.UpdatedAt = DateTime.Now;

            _context.CartItems.Remove(cartItem);

            _context.SaveChanges();

            return true;
        }

        // 5. Clear customer's cart
        public bool ClearCart(string customerId)
        {
            Cart? cart = _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (cart == null)
                return false;

            _context.CartItems.RemoveRange(cart.CartItems);

            cart.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            return true;
        }
    }
}
