using System;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using MachineMarket.MVC.Models;
using Microsoft.AspNetCore.Authorization;

namespace MachineMarket.MVC.Controllers;

public class CartController : Controller
{
    private readonly ApiClient _api;

    public CartController(ApiClient api)
    {
        _api = api;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            var detailsUrl = Url.Action("Details", "Products", new { id = productId });
            return RedirectToAction("Login", "Account", new { returnUrl = detailsUrl });
        }

        var result = await _api.PostAsync<object>("api/cart/items", new { productId, quantity });

        if (result.Success)
            TempData["Success"] = "Ürün sepete eklendi.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction("Details", "Products", new { id = productId });
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var result = await _api.GetAsync<CartDto>("api/cart");
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return View(new CartDto());
        }

        return View(result.Data ?? new CartDto());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var result = await _api.PutAsync<object>($"api/cart/items/{productId}", new { quantity });
        if (!result.Success)
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int productId)
    {
        var result = await _api.DeleteAsync<object>($"api/cart/items/{productId}");
        if (!result.Success)
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}
