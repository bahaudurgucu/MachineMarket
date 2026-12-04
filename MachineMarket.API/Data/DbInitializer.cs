using System;
using MachineMarket.API.Models;
using MachineMarket.API.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MachineMarket.API.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        var categories = new List<Category>
        {
            new() { Name = "CNC Tezgahları", Description = "CNC torna, freze ve işleme merkezleri" },
            new() { Name = "Torna ve Frezeler", Description = "Konvansiyonel torna ve freze tezgahları" },
            new() { Name = "Forklift ve Yükleme", Description = "Forklift, transpalet ve istif makineleri" },
            new() { Name = "Jeneratör ve Kompresör", Description = "Jeneratör, kompresör ve enerji ekipmanları" },
            new() { Name = "Kaynak Makineleri", Description = "Kaynak makineleri ve kesim ekipmanları" },
            new() { Name = "Paketleme Makineleri", Description = "Paketleme, etiketleme ve sarma makineleri" }
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        var products = new List<Product>
        {
            new() { Name = "Mazak CNC Torna 2015", Description = "Bakımlı, düşük kullanımlı CNC torna tezgahı.", Price = 450000, StockQuantity = 1, Condition = MachineCondition.Good, CategoryId = categories[0].Id },
            new() { Name = "Haas CNC Freze", Description = "3 eksen dikey işleme merkezi, az kullanılmış.", Price = 620000, StockQuantity = 2, Condition = MachineCondition.VeryGood, CategoryId = categories[0].Id },
            new() { Name = "Konvansiyonel Torna 1500mm", Description = "Eski ama sağlam çalışan torna tezgahı.", Price = 85000, StockQuantity = 3, Condition = MachineCondition.Bad, CategoryId = categories[1].Id },
            new() { Name = "Toyota Forklift 3 Ton", Description = "Dizel, 3 ton kapasiteli forklift.", Price = 280000, StockQuantity = 4, Condition = MachineCondition.Good, CategoryId = categories[2].Id },
            new() { Name = "Atlas Copco Kompresör 50 HP", Description = "Vidalı tip endüstriyel kompresör.", Price = 190000, StockQuantity = 2, Condition = MachineCondition.VeryGood, CategoryId = categories[3].Id }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
    public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminEmail = "admin@machinemarket.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                FullName = "Admin",
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, "Admin123.!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
