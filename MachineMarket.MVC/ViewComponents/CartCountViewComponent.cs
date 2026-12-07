using System;
using MachineMarket.MVC.Models;
using MachineMarket.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.ViewComponents;

public class CartCountViewComponent : ViewComponent
{
    private readonly ApiClient _api;

    public CartCountViewComponent(ApiClient api)
    {
        _api = api;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var count = 0;

        if (User.Identity?.IsAuthenticated == true)
        {
            var result = await _api.GetAsync<CartDto>("api/cart");
            if (result.Success && result.Data != null)
                count = result.Data.Items.Sum(i => i.Quantity);
        }

        return View(count);
    }
}
