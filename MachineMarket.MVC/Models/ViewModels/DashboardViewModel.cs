using System;

namespace MachineMarket.MVC.Models;

public class DashboardViewModel
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int OrderCount { get; set; }
    public int PendingOrderCount { get; set; }
    public decimal Revenue { get; set; }
    public int OutOfStockCount { get; set; }

    public List<OrderDto> RecentOrders { get; set; } = new();
    public List<ProductDto> LowStockProducts { get; set; } = new();
    public List<ReviewDto> RecentReviews { get; set; } = new();
}
