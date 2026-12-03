
using Ecommerce.Models;
using Ecommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    //[Authorize(Roles = "Owner")]
    public class OrderManagementController : Controller
    {
        private readonly OrderService _orderService;

        public OrderManagementController(OrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: OrderManagement
        public IActionResult Index()
        {
            var dashboard = _orderService.GetOrderDashboard();

            return View(dashboard);
        }

        // GET: OrderManagement/Details/5
        public IActionResult Details(int id)
        {
            var order = _orderService.GetOrderForManagement(id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // POST: OrderManagement/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, OrderStatus status)
        {
            bool updated = _orderService.UpdateOrderStatus(id, status);

            if (updated)
                TempData["Success"] = "Order status updated successfully.";
            else
                TempData["Error"] = "The order status could not be updated.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
