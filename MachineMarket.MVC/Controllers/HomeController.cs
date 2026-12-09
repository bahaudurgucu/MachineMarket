using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;

namespace MachineMarket.MVC.Controllers;

public class HomeController : Controller
{
    private readonly ApiClient _api;

    public HomeController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel();

        var productsResult = await _api.GetAsync<List<ProductDto>>("api/products");
        var categoriesResult = await _api.GetAsync<List<CategoryDto>>("api/categories");

        if (!productsResult.Success || !categoriesResult.Success)
            model.Error = productsResult.Error ?? categoriesResult.Error;

        var products = productsResult.Data ?? new List<ProductDto>();
        var categories = categoriesResult.Data ?? new List<CategoryDto>();

        // Son eklenen 8 ürün (Id büyük olan daha yeni)
        model.LatestProducts = products.OrderByDescending(p => p.Id).Take(8).ToList();

        // Her kategori için ürün sayısı
        model.Categories = categories
            .Select(cat => new HomeCategoryItem
            {
                Id = cat.Id,
                Name = cat.Name,
                Description = cat.Description,
                ProductCount = products.Count(p => p.CategoryId == cat.Id)
            })
            .ToList();

        return View(model);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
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
