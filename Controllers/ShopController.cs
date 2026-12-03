
using Ecommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    public class ShopController : Controller
    {
        private readonly ProductService _productService;

        public ShopController(ProductService productService)
        {
            _productService = productService;
        }

        // Display available products to customers
        [HttpGet]
        public IActionResult Index()
        {
            var products = _productService.GetAvailableProducts();

            return View(products);
        }
    }
}
