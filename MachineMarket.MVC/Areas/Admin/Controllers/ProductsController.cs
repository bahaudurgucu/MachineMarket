using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.Areas.Admin.Controllers;

public class ProductsController : AdminBaseController
{
    private readonly ApiClient _api;

    public ProductsController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(int? categoryId, string? condition, bool outOfStock = false)
    {
        var result = await _api.GetAsync<List<ProductDto>>("api/products");
        if (!result.Success)
            TempData["Error"] = result.Error;

        var categoriesResult = await _api.GetAsync<List<CategoryDto>>("api/categories");

        var products = result.Data ?? new List<ProductDto>();
        var categories = categoriesResult.Data ?? new List<CategoryDto>();

        ViewBag.Categories = categories;
        ViewBag.TotalCount = products.Count;
        ViewBag.OutOfStockCount = products.Count(p => p.StockQuantity == 0);
        ViewBag.CategoryCounts = products.GroupBy(p => p.CategoryId).ToDictionary(g => g.Key, g => g.Count());
        ViewBag.ConditionCounts = products.GroupBy(p => p.Condition).ToDictionary(g => g.Key, g => g.Count());
        ViewBag.CategoryId = categoryId;
        ViewBag.Condition = condition;
        ViewBag.OutOfStock = outOfStock;

        if (categoryId.HasValue)
            products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
        if (!string.IsNullOrWhiteSpace(condition))
            products = products.Where(p => p.Condition == condition).ToList();
        if (outOfStock)
            products = products.Where(p => p.StockQuantity == 0).ToList();

        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await _api.GetAsync<ProductDto>($"api/products/{id}");
        if (!result.Success || result.Data == null)
            return NotFound();

        return View(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel { StockQuantity = 1 };
        await LoadCategoriesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model);
            return View(model);
        }

        var uploadError = await UploadImageIfAnyAsync(model);
        if (uploadError != null)
        {
            ModelState.AddModelError(nameof(model.ImageFile), uploadError);
            await LoadCategoriesAsync(model);
            return View(model);
        }

        var result = await _api.PostAsync<object>("api/products", ToRequest(model));
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Ürün eklenemedi.");
            await LoadCategoriesAsync(model);
            return View(model);
        }

        TempData["Success"] = "Ürün eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _api.GetAsync<ProductDto>($"api/products/{id}");
        if (!result.Success || result.Data == null)
            return NotFound();

        var p = result.Data;
        var model = new ProductFormViewModel
        {
            Id = p.Id,
            Name = p.Name,
            CategoryId = p.CategoryId,
            Condition = p.Condition,
            Price = (int)Math.Round(p.Price),
            StockQuantity = p.StockQuantity,
            ImageUrl = p.ImageUrl,
            Description = p.Description
        };
        await LoadCategoriesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model);
            return View(model);
        }

        var uploadError = await UploadImageIfAnyAsync(model);
        if (uploadError != null)
        {
            ModelState.AddModelError(nameof(model.ImageFile), uploadError);
            await LoadCategoriesAsync(model);
            return View(model);
        }

        var result = await _api.PutAsync<object>($"api/products/{model.Id}", ToRequest(model));
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Ürün güncellenemedi.");
            await LoadCategoriesAsync(model);
            return View(model);
        }

        TempData["Success"] = "Ürün güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _api.DeleteAsync<object>($"api/products/{id}");
        if (result.Success)
            TempData["Success"] = "Ürün silindi.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(ProductFormViewModel model)
    {
        var result = await _api.GetAsync<List<CategoryDto>>("api/categories");
        model.Categories = result.Data ?? new List<CategoryDto>();
    }

    private async Task<string?> UploadImageIfAnyAsync(ProductFormViewModel model)
    {
        if (model.ImageFile == null || model.ImageFile.Length == 0)
            return null;

        var result = await _api.UploadProductImageAsync(model.ImageFile);
        if (!result.Success)
            return result.Error ?? "Resim yüklenemedi.";

        model.ImageUrl = result.Data;
        return null;
    }

    private static object ToRequest(ProductFormViewModel m) => new
    {
        m.Name,
        m.Description,
        m.Price,
        m.StockQuantity,
        m.Condition,
        ImageUrl = string.IsNullOrWhiteSpace(m.ImageUrl) ? null : m.ImageUrl.Trim(),
        m.CategoryId
    };
}
