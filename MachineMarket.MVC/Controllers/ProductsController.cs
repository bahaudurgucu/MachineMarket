using System;
using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.Controllers;

public class ProductsController : Controller
{
    private readonly ApiClient _api;

    public ProductsController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await _api.GetAsync<ProductDto>($"api/products/{id}");
        if (!result.Success || result.Data == null)
            return NotFound();

        return View(result.Data);
    }
}
