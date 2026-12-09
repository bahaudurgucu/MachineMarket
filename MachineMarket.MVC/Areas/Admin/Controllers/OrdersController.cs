using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.Areas.Admin.Controllers;

public class OrdersController : AdminBaseController
{
    private readonly ApiClient _api;

    public OrdersController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(string? status)
    {
        var result = await _api.GetAsync<List<OrderDto>>("api/orders/all");
        if (!result.Success)
            TempData["Error"] = result.Error;

        var orders = result.Data ?? new List<OrderDto>();

        ViewBag.Counts = orders.GroupBy(o => o.Status).ToDictionary(g => g.Key, g => g.Count());
        ViewBag.TotalCount = orders.Count;
        ViewBag.Status = status;

        if (!string.IsNullOrWhiteSpace(status))
            orders = orders.Where(o => o.Status == status).ToList();

        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await _api.GetAsync<List<OrderDto>>("api/orders/all");
        var order = result.Data?.FirstOrDefault(o => o.Id == id);
        if (order == null)
            return NotFound();

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status, bool returnToDetails = false)
    {
        var result = await _api.PutAsync<object>($"api/orders/{id}/status", new { status });
        if (result.Success)
            TempData["Success"] = $"Sipariş #{id} durumu güncellendi.";
        else
            TempData["Error"] = result.Error;

        if (returnToDetails)
            return RedirectToAction(nameof(Details), new { id });

        return RedirectToAction(nameof(Index));
    }
}
