
using Ecommerce.Data;
using Ecommerce.Models;
using Ecommerce.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Services
{
    public class OrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Place an order from the customer's cart
        public int PlaceOrder(
            OrderViewModel model,
            string customerId,
            decimal deliveryFee = 0)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                throw new ArgumentException("Customer ID is required.");

            if (string.IsNullOrWhiteSpace(model.DeliveryAddress))
                throw new InvalidOperationException("Delivery address is required.");

            if (string.IsNullOrWhiteSpace(model.CustomerPhone))
                throw new InvalidOperationException("Customer phone is required.");

            if (deliveryFee < 0)
                throw new InvalidOperationException("Invalid delivery fee.");

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var cart = _context.Carts
                    .Include(c => c.CartItems)
                        .ThenInclude(ci => ci.Product)
                    .FirstOrDefault(c => c.CustomerId == customerId);

                if (cart == null || !cart.CartItems.Any())
                    throw new InvalidOperationException("Your cart is empty.");

                decimal subTotal = 0;

                // Validate stock and calculate prices from the database
                foreach (var item in cart.CartItems)
                {
                    if (!item.Product.IsAvailable)
                        throw new InvalidOperationException(
                            $"{item.Product.ProductName} is no longer available.");

                    if (item.Quantity <= 0 ||
                        item.Quantity > item.Product.QuantityInStock)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for {item.Product.ProductName}.");
                    }

                    subTotal += item.Product.Price * item.Quantity;
                }

                var order = new Order
                {
                    OrderNumber = "ORD-" + Guid.NewGuid()
                        .ToString("N").Substring(0, 12).ToUpper(),

                    OrderDate = DateTime.UtcNow,
                    CustomerId = customerId,
                    DeliveryAddress = model.DeliveryAddress,
                    CustomerPhone = model.CustomerPhone,
                    Notes = model.Notes,
                    SubTotal = subTotal,
                    DeliveryFee = deliveryFee,
                    GrandTotal = subTotal + deliveryFee,
                    AmountPaid = 0,
                    Balance = subTotal + deliveryFee,
                    Status = OrderStatus.Pending,
                    PaymentStatus = PaymentStatus.Unpaid
                };

                _context.Orders.Add(order);

                foreach (var item in cart.CartItems)
                {
                    var orderItem = new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price,
                        TotalPrice = item.Product.Price * item.Quantity,
                        Order = order
                    };

                    _context.OrderItems.Add(orderItem);

                    // Reduce available stock
                    item.Product.QuantityInStock -= item.Quantity;
                }

                // Remove purchased items from the cart
                _context.CartItems.RemoveRange(cart.CartItems);

                _context.SaveChanges();

                int orderId = order.OrderId;

                transaction.Commit();

                return orderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // 2. Get all orders belonging to a customer
        public List<OrderViewModel> GetCustomerOrders(string customerId)
        {
            return _context.Orders
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    OrderDate = o.OrderDate,
                    DeliveryAddress = o.DeliveryAddress,
                    CustomerPhone = o.CustomerPhone,
                    SubTotal = o.SubTotal,
                    DeliveryFee = o.DeliveryFee,
                    GrandTotal = o.GrandTotal,
                    AmountPaid = o.AmountPaid,
                    Balance = o.Balance,
                    Status = o.Status,
                    PaymentStatus = o.PaymentStatus
                })
                .ToList();
        }

        // 3. Get one order belonging to a customer
        public OrderViewModel? GetOrderById(int orderId, string customerId)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o =>
                    o.OrderId == orderId &&
                    o.CustomerId == customerId);

            if (order == null)
                return null;

            return new OrderViewModel
            {
                OrderId = order.OrderId,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                DeliveryAddress = order.DeliveryAddress,
                CustomerPhone = order.CustomerPhone,
                Notes = order.Notes,
                SubTotal = order.SubTotal,
                DeliveryFee = order.DeliveryFee,
                GrandTotal = order.GrandTotal,
                AmountPaid = order.AmountPaid,
                Balance = order.Balance,
                Status = order.Status,
                PaymentStatus = order.PaymentStatus,

                OrderItems = order.OrderItems.Select(item =>
                    new OrderItemViewModel
                    {
                        OrderItemId = item.OrderItemId,
                        ProductId = item.ProductId,
                        ProductName = item.Product.ProductName,
                        ProductImage = item.Product.ProductImage,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    }).ToList()
            };
        }

        // 4. Get all orders for company management
        public List<OrderViewModel> GetAllOrders()
        {
            return _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    OrderDate = o.OrderDate,
                    DeliveryAddress = o.DeliveryAddress,
                    CustomerPhone = o.CustomerPhone,
                    SubTotal = o.SubTotal,
                    DeliveryFee = o.DeliveryFee,
                    GrandTotal = o.GrandTotal,
                    AmountPaid = o.AmountPaid,
                    Balance = o.Balance,
                    Status = o.Status,
                    PaymentStatus = o.PaymentStatus
                })
                .ToList();
        }

        // 5. Update order status

        public bool UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var order = _context.Orders
                .FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
                return false;

            if (!Enum.IsDefined(typeof(OrderStatus), status))
                return false;

            if (order.Status == OrderStatus.Cancelled ||
                order.Status == OrderStatus.Delivered)
                return false;

            bool validTransition = order.Status switch
            {
                OrderStatus.Pending =>
                    status == OrderStatus.Confirmed,

                OrderStatus.Confirmed =>
                    status == OrderStatus.Processing,

                OrderStatus.Processing =>
                    status == OrderStatus.Shipped,

                OrderStatus.Shipped =>
                    status == OrderStatus.Delivered,

                _ => false
            };

            if (!validTransition)
                return false;

            order.Status = status;

            _context.SaveChanges();

            return true;
        }


        // 6. Cancel an order and restore stock
        public bool CancelOrder(int orderId, string customerId)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var order = _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefault(o =>
                        o.OrderId == orderId &&
                        o.CustomerId == customerId);

                if (order == null)
                    return false;

                // Do not allow cancellation after dispatch or delivery
                if (order.Status == OrderStatus.Shipped ||
                    order.Status == OrderStatus.Delivered ||
                    order.Status == OrderStatus.Cancelled)
                    return false;

                foreach (var item in order.OrderItems)
                {
                    var product = _context.Products
                        .FirstOrDefault(p => p.ProductId == item.ProductId);

                    if (product != null)
                        product.QuantityInStock += item.Quantity;
                }

                order.Status = OrderStatus.Cancelled;

                _context.SaveChanges();

                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        public OrderViewModel? GetOrderForManagement(int orderId)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
                return null;

            return new OrderViewModel
            {
                OrderId = order.OrderId,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                DeliveryAddress = order.DeliveryAddress,
                CustomerPhone = order.CustomerPhone,
                Notes = order.Notes,
                SubTotal = order.SubTotal,
                DeliveryFee = order.DeliveryFee,
                GrandTotal = order.GrandTotal,
                AmountPaid = order.AmountPaid,
                Balance = order.Balance,
                Status = order.Status,
                PaymentStatus = order.PaymentStatus,

                OrderItems = order.OrderItems.Select(item =>
                    new OrderItemViewModel
                    {
                        OrderItemId = item.OrderItemId,
                        ProductId = item.ProductId,
                        ProductName = item.Product.ProductName,
                        ProductImage = item.Product.ProductImage,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    }).ToList()
            };
        }



        public OrderDashboardViewModel GetOrderDashboard()
        {
            var orders = _context.Orders.AsNoTracking();

            return new OrderDashboardViewModel
            {
                // Total number of orders, excluding cancelled orders
                TotalOrders = orders.Count(
                    o => o.Status != OrderStatus.Cancelled),

                // Orders awaiting confirmation
                PendingOrders = orders.Count(
                    o => o.Status == OrderStatus.Pending),

                // Successfully delivered orders
                CompletedOrders = orders.Count(
                    o => o.Status == OrderStatus.Delivered),

                // Actual money received from customers
                TotalRevenue = orders
                    .Where(o => o.Status != OrderStatus.Cancelled)
                    .Sum(o => (decimal?)o.AmountPaid) ?? 0,

                // Latest 10 orders
                RecentOrders = orders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(10)
                    .Select(o => new OrderViewModel
                    {
                        OrderId = o.OrderId,
                        OrderNumber = o.OrderNumber,
                        OrderDate = o.OrderDate,
                        CustomerPhone = o.CustomerPhone,
                        DeliveryAddress = o.DeliveryAddress,
                        GrandTotal = o.GrandTotal,
                        AmountPaid = o.AmountPaid,
                        Balance = o.Balance,
                        Status = o.Status,
                        PaymentStatus = o.PaymentStatus
                    })
                    .ToList()
            };
        }

    }
}
