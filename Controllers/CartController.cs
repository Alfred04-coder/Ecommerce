
using Ecommerce.Models;
using Ecommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly CartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(
            CartService cartService,
            UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }

        // 1. Display customer's cart
        [HttpGet]
        public IActionResult Index()
        {
            string? customerId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(customerId))
                return Challenge();

            var cart = _cartService.GetCart(customerId);

            return View(cart);
        }

        // 2. Add product to cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            string? customerId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(customerId))
                return Challenge();

            bool result = _cartService.AddToCart(
                customerId, productId, quantity);

            if (result)
                TempData["Success"] = "Product added to cart successfully.";
            else
                TempData["Error"] =
                    "Unable to add product. Check its availability and stock.";

            return RedirectToAction(nameof(Index));
        }

        // 3. Update cart item quantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCartItem(int cartItemId, int quantity)
        {
            string? customerId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(customerId))
                return Challenge();

            bool result = _cartService.UpdateCartItem(
                customerId, cartItemId, quantity);

            if (result)
                TempData["Success"] = "Cart quantity updated successfully.";
            else
                TempData["Error"] =
                    "Unable to update quantity. Check the available stock.";

            return RedirectToAction(nameof(Index));
        }

        // 4. Remove item from cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveCartItem(int cartItemId)
        {
            string? customerId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(customerId))
                return Challenge();

            bool result = _cartService.RemoveCartItem(
                customerId, cartItemId);

            if (result)
                TempData["Success"] = "Product removed from cart.";
            else
                TempData["Error"] = "Unable to remove product from cart.";

            return RedirectToAction(nameof(Index));
        }

        // 5. Clear customer's cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearCart()
        {
            string? customerId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(customerId))
                return Challenge();

            bool result = _cartService.ClearCart(customerId);

            if (result)
                TempData["Success"] = "Your cart has been cleared.";
            else
                TempData["Error"] = "Your cart is already empty.";

            return RedirectToAction(nameof(Index));
        }
    }
}
