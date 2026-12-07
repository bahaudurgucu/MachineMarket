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

    // GET /Admin/Orders  -> tüm kullanıcıların siparişleri
    public async Task<IActionResult> Index()
    {
        var result = await _api.GetAsync<List<OrderDto>>("api/orders/all");
        if (!result.Success)
            TempData["Error"] = result.Error;

        return View(result.Data ?? new List<OrderDto>());
    }

    // POST /Admin/Orders/UpdateStatus  -> sipariş durumunu değiştirir
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var result = await _api.PutAsync<object>($"api/orders/{id}/status", new { status });
        if (result.Success)
            TempData["Success"] = $"Sipariş #{id} durumu güncellendi.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}
