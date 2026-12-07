using System;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.MVC.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    public IActionResult Index()
    {
        return View();
    }
}
