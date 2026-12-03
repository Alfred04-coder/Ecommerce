
using Ecommerce.Models;
using Ecommerce.Services;
using Ecommerce.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly OrderService _orderService;
        private readonly CartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(
            OrderService orderService,
            CartService cartService,
            UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _cartService = cartService;
            _userManager = userManager;
        }

        // GET: Order/Checkout
        [HttpGet]
        public IActionResult Checkout()
        {
            string customerId = _userManager.GetUserId(User)!;

            var cart = _cartService.GetCart(customerId);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            var model = new OrderViewModel
            {
                OrderItems = cart.CartItems.Select(item =>
                    new OrderItemViewModel
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = item.Price
                    }).ToList(),

                SubTotal = cart.GrandTotal,
                DeliveryFee = 0,
                GrandTotal = cart.GrandTotal
            };

            return View(model);
        }

        // POST: Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(OrderViewModel model)
        {
            string customerId = _userManager.GetUserId(User)!;

            if (!ModelState.IsValid)
            {
                ReloadCheckoutItems(model, customerId);
                return View(model);
            }

            try
            {
                // Delivery fee is zero for now.
                // The service calculates the actual product total from the database.
                int orderId = _orderService.PlaceOrder(
                    model,
                    customerId,
                    deliveryFee: 0);

                TempData["Success"] = "Your order has been placed successfully!";

                return RedirectToAction(nameof(Details),
                    new { id = orderId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                ReloadCheckoutItems(model, customerId);
                return View(model);
            }
        }

        // GET: Order/Index
        public IActionResult Index()
        {
            string customerId = _userManager.GetUserId(User)!;

            var orders = _orderService.GetCustomerOrders(customerId);

            return View(orders);
        }

        // GET: Order/Details/5
        public IActionResult Details(int id)
        {
            string customerId = _userManager.GetUserId(User)!;

            var order = _orderService.GetOrderById(id, customerId);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // POST: Order/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            string customerId = _userManager.GetUserId(User)!;

            bool cancelled = _orderService.CancelOrder(id, customerId);

            if (cancelled)
                TempData["Success"] = "Your order has been cancelled.";
            else
                TempData["Error"] =
                    "This order could not be cancelled.";

            return RedirectToAction(nameof(Details),
                new { id });
        }

        // Reload cart items when checkout validation fails
        private void ReloadCheckoutItems(
            OrderViewModel model,
            string customerId)
        {
            var cart = _cartService.GetCart(customerId);

            if (cart == null)
                return;

            model.OrderItems = cart.CartItems.Select(item =>
                new OrderItemViewModel
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                }).ToList();

            model.SubTotal = cart.GrandTotal;
            model.DeliveryFee = 0;
            model.GrandTotal = cart.GrandTotal;
        }
    }
}
