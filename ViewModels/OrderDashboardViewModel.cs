
namespace Ecommerce.ViewModels
{
    public class OrderDashboardViewModel
    {
        public int TotalOrders { get; set; }

        public int PendingOrders { get; set; }

        public int CompletedOrders { get; set; }

        public decimal TotalRevenue { get; set; }

        public List<OrderViewModel> RecentOrders { get; set; } = new();
    }
}
