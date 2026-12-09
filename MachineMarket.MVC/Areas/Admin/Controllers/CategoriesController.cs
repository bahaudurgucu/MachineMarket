using System;
using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.Areas.Admin.Controllers;

public class CategoriesController : AdminBaseController
{
    private readonly ApiClient _api;

    public CategoriesController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _api.GetAsync<List<CategoryDto>>("api/categories");
        if (!result.Success)
            TempData["Error"] = result.Error;

        var productsResult = await _api.GetAsync<List<ProductDto>>("api/products");
        ViewBag.ProductCounts = (productsResult.Data ?? new List<ProductDto>())
            .GroupBy(p => p.CategoryId)
            .ToDictionary(g => g.Key, g => g.Count());

        return View(result.Data ?? new List<CategoryDto>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _api.PostAsync<object>("api/categories", new { model.Name, model.Description });
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Kategori eklenemedi.");
            return View(model);
        }

        TempData["Success"] = "Kategori eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _api.GetAsync<CategoryDto>($"api/categories/{id}");
        if (!result.Success || result.Data == null)
            return NotFound();

        return View(new CategoryFormViewModel
        {
            Id = result.Data.Id,
            Name = result.Data.Name,
            Description = result.Data.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _api.PutAsync<object>($"api/categories/{model.Id}", new { model.Name, model.Description });
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Kategori güncellenemedi.");
            return View(model);
        }

        TempData["Success"] = "Kategori güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _api.DeleteAsync<object>($"api/categories/{id}");
        if (result.Success)
            TempData["Success"] = "Kategori silindi.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}
