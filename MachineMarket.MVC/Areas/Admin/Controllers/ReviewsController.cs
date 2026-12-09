using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.Areas.Admin.Controllers;

public class ReviewsController : AdminBaseController
{
    private readonly ApiClient _api;

    public ReviewsController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(int? productId, int? rating)
    {
        var result = await _api.GetAsync<List<ReviewDto>>("api/reviews");
        if (!result.Success)
            TempData["Error"] = result.Error;

        var reviews = result.Data ?? new List<ReviewDto>();

        ViewBag.TotalCount = reviews.Count;
        ViewBag.RatingCounts = reviews.GroupBy(r => r.Rating).ToDictionary(g => g.Key, g => g.Count());
        ViewBag.ProductId = productId;
        ViewBag.Rating = rating;

        if (productId.HasValue)
        {
            reviews = reviews.Where(r => r.ProductId == productId.Value).ToList();
            ViewBag.ProductName = reviews.FirstOrDefault()?.ProductName;
        }
        if (rating.HasValue)
            reviews = reviews.Where(r => r.Rating == rating.Value).ToList();

        return View(reviews);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int? productId)
    {
        var result = await _api.DeleteAsync<object>($"api/reviews/{id}");
        if (result.Success)
            TempData["Success"] = "Yorum silindi.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index), new { productId });
    }
}
