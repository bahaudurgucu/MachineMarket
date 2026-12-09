using System;
using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    private readonly ApiClient _api;

    public DashboardController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var productsResult = await _api.GetAsync<List<ProductDto>>("api/products");
        var categoriesResult = await _api.GetAsync<List<CategoryDto>>("api/categories");
        var ordersResult = await _api.GetAsync<List<OrderDto>>("api/orders/all");
        var reviewsResult = await _api.GetAsync<List<ReviewDto>>("api/reviews");

        if (!productsResult.Success || !categoriesResult.Success || !ordersResult.Success)
            TempData["Error"] = productsResult.Error ?? categoriesResult.Error ?? ordersResult.Error;

        var products = productsResult.Data ?? new List<ProductDto>();
        var categories = categoriesResult.Data ?? new List<CategoryDto>();
        var orders = ordersResult.Data ?? new List<OrderDto>();
        var reviews = reviewsResult.Data ?? new List<ReviewDto>();

        var model = new DashboardViewModel
        {
            ProductCount = products.Count,
            CategoryCount = categories.Count,
            OrderCount = orders.Count,
            PendingOrderCount = orders.Count(o => o.Status == "Pending"),
            Revenue = orders.Where(o => o.Status != "Cancelled").Sum(o => o.TotalAmount),
            OutOfStockCount = products.Count(p => p.StockQuantity == 0),
            RecentOrders = orders.OrderByDescending(o => o.OrderDate).Take(5).ToList(),
            LowStockProducts = products.Where(p => p.StockQuantity <= 2)
                                       .OrderBy(p => p.StockQuantity)
                                       .Take(5)
                                       .ToList(),
            RecentReviews = reviews.OrderByDescending(r => r.CreatedAt).Take(5).ToList()
        };

        return View(model);
    }
}
