using System;
using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ApiClient _api;

    public OrdersController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _api.GetAsync<List<OrderDto>>("api/orders");
        if (!result.Success)
            TempData["Error"] = result.Error;

        // Kullanıcının daha önce verdiği puanlar (ürün numarasına göre)
        var reviewsResult = await _api.GetAsync<List<ReviewDto>>("api/reviews/mine");
        ViewBag.MyReviews = (reviewsResult.Data ?? new List<ReviewDto>())
            .ToDictionary(r => r.ProductId, r => r);

        return View(result.Data ?? new List<OrderDto>());
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = await LoadCartAsync();
        if (!cart.Items.Any())
        {
            TempData["Error"] = "Sepetiniz boş.";
            return RedirectToAction("Index", "Cart");
        }

        return View(new CheckoutViewModel { Cart = cart, FullName = User.Identity?.Name ?? "" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = await LoadCartAsync();
        if (!cart.Items.Any())
        {
            TempData["Error"] = "Sepetiniz boş.";
            return RedirectToAction("Index", "Cart");
        }

        model.Cart = cart;
        if (!ModelState.IsValid)
            return View(model);

        var result = await _api.PostAsync<OrderCreatedDto>("api/orders", new
        {
            ContactName = model.FullName,
            ContactPhone = new string(model.Phone.Where(char.IsDigit).ToArray()),
            model.Note
        });
        if (!result.Success || result.Data?.Order == null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Sipariş oluşturulamadı.");
            return View(model);
        }

        return RedirectToAction(nameof(Confirmation), new { id = result.Data.Order.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var result = await _api.GetAsync<List<OrderDto>>("api/orders");
        var order = result.Data?.FirstOrDefault(o => o.Id == id);
        if (order == null)
            return NotFound();

        return View(order);
    }

    private async Task<CartDto> LoadCartAsync()
    {
        var result = await _api.GetAsync<CartDto>("api/cart");
        return result.Data ?? new CartDto();
    }
}