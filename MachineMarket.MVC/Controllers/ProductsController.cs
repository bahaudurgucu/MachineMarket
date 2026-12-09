using System;
using MachineMarket.MVC.Models;
using System.Globalization;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace MachineMarket.MVC.Controllers;

public class ProductsController : Controller
{
    private readonly ApiClient _api;

    public ProductsController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(
    int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, string? condition, string? sort)
    {

        var query = new Dictionary<string, string?>();
        if (categoryId.HasValue)
            query["categoryId"] = categoryId.Value.ToString();
        if (!string.IsNullOrWhiteSpace(search))
            query["search"] = search.Trim();
        if (minPrice.HasValue)
            query["minPrice"] = minPrice.Value.ToString(CultureInfo.InvariantCulture);
        if (maxPrice.HasValue)
            query["maxPrice"] = maxPrice.Value.ToString(CultureInfo.InvariantCulture);
        if (!string.IsNullOrWhiteSpace(condition))
            query["condition"] = condition;

        var url = QueryHelpers.AddQueryString("api/products", query);

        var model = new ProductListViewModel
        {
            CategoryId = categoryId,
            Search = search,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Condition = condition,
            Sort = sort
        };

        var productsResult = await _api.GetAsync<List<ProductDto>>(url);
        if (productsResult.Success)
            model.Products = SortProducts(productsResult.Data ?? new(), sort);
        else
            model.Error = productsResult.Error;

        var categoriesResult = await _api.GetAsync<List<CategoryDto>>("api/categories");
        if (categoriesResult.Success)
            model.Categories = categoriesResult.Data ?? new();

        return View(model);
    }

    // Sıralama: fiyat artan/azalan veya isme göre
    private static List<ProductDto> SortProducts(List<ProductDto> products, string? sort)
    {
        return sort switch
        {
            "price_asc" => products.OrderBy(p => p.Price).ToList(),
            "price_desc" => products.OrderByDescending(p => p.Price).ToList(),
            _ => products
        };
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await _api.GetAsync<ProductDto>($"api/products/{id}");
        if (!result.Success || result.Data == null)
            return NotFound();

        var reviewsResult = await _api.GetAsync<ProductReviewsDto>($"api/products/{id}/reviews");
        ViewBag.Reviews = reviewsResult.Data ?? new ProductReviewsDto();

        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> AddReview(int id, int rating, string? comment, string? returnTo)
    {
        var result = await _api.PostAsync<object>($"api/products/{id}/reviews", new { Rating = rating, Comment = comment });
        if (result.Success)
            TempData["Success"] = "Yorumun eklendi, teşekkürler.";
        else
            TempData["Error"] = result.Error;

        // Siparişlerim sayfasından geldiyse oraya dön
        if (returnTo == "orders")
            return RedirectToAction("Index", "Orders");

        return Redirect(Url.Action(nameof(Details), new { id }) + "#yorumlar");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> EditReview(int id, int productId, int rating, string? comment, string? returnTo)
    {
        var result = await _api.PutAsync<object>($"api/reviews/{id}", new { Rating = rating, Comment = comment });
        if (result.Success)
            TempData["Success"] = "Yorumun güncellendi.";
        else
            TempData["Error"] = result.Error;

        if (returnTo == "orders")
            return RedirectToAction("Index", "Orders");

        return Redirect(Url.Action(nameof(Details), new { id = productId }) + "#yorumlar");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> DeleteReview(int id, int productId)
    {
        var result = await _api.DeleteAsync<object>($"api/reviews/{id}");
        if (result.Success)
            TempData["Success"] = "Yorum silindi.";
        else
            TempData["Error"] = result.Error;

        return Redirect(Url.Action(nameof(Details), new { id = productId }) + "#yorumlar");
    }
}
