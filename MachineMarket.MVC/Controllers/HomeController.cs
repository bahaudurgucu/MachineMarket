using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MachineMarket.MVC.Models;
using System.Globalization;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.WebUtilities;

namespace MachineMarket.MVC.Controllers;

public class HomeController : Controller
{
    private readonly ApiClient _api;

    public HomeController(ApiClient api)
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
            "name" => products.OrderBy(p => p.Name).ToList(),
            _ => products
        };
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
