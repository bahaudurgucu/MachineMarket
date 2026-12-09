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
            new() { Name = "Paketleme Makineleri", Description = "Paketleme, etiketleme ve sarma makineleri" },
            new() { Name = "Enjeksiyon Makineleri", Description = "Plastik enjeksiyon makineleri" }
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        // Örnek ürün fotoğrafları API'nin wwwroot/uploads/products klasöründe durur
        const string img = "http://localhost:5180/uploads/products/";

        var products = new List<Product>
        {
            new() { Name = "Mazak CNC Torna 2015", Description = "Bakımlı, düşük kullanımlı CNC torna tezgahı.", Price = 450000, StockQuantity = 1, Condition = MachineCondition.Good, CategoryId = categories[0].Id },
            new() { Name = "Haas CNC Freze", Description = "3 eksen dikey işleme merkezi, az kullanılmış.", Price = 620000, StockQuantity = 2, Condition = MachineCondition.VeryGood, CategoryId = categories[0].Id },
            new() { Name = "Konvansiyonel Torna 1500mm", Description = "Eski ama sağlam çalışan torna tezgahı.", Price = 85000, StockQuantity = 3, Condition = MachineCondition.Bad, ImageUrl = img + "5ed63414-36fb-40a8-8047-9e205d27d4bb.png", CategoryId = categories[1].Id },
            new() { Name = "Toyota Forklift 3 Ton", Description = "Dizel, 3 ton kapasiteli forklift.", Price = 280000, StockQuantity = 4, Condition = MachineCondition.Good, CategoryId = categories[2].Id },
            new() { Name = "Atlas Copco Kompresör 50 HP", Description = "Vidalı tip endüstriyel kompresör.", Price = 190000, StockQuantity = 2, Condition = MachineCondition.VeryGood, ImageUrl = img + "a4a01618-d1a9-4c6a-a357-2e903be99ac6.png", CategoryId = categories[3].Id },
            new() { Name = "Kemppi MIG/MAG Kaynak Makinesi 400 A", Description = "400 amper, su soğutmalı, az kullanılmış. Bakımı yapılmış, kablo seti dahil.", Price = 85000, StockQuantity = 3, Condition = MachineCondition.VeryGood, ImageUrl = img + "5b228af1-c20c-46b9-b499-dc90f4d96d2b.jpg", CategoryId = categories[4].Id },
            new() { Name = "ESAB TIG Kaynak Makinesi 300 A", Description = "300 amper AC/DC TIG, çalışır durumda. Pedal ve torç seti ile birlikte.", Price = 58000, StockQuantity = 2, Condition = MachineCondition.Good, ImageUrl = img + "a3401c8e-e1f7-4629-a5ad-91ebc74834b3.png", CategoryId = categories[4].Id },
            new() { Name = "Multivac Vakumlu Paketleme Makinesi", Description = "Gıda ve sanayi ürünleri için vakumlu paketleme hattı, düzenli bakımlı.", Price = 245000, StockQuantity = 1, Condition = MachineCondition.Good, ImageUrl = img + "e3e64aa4-4ea7-41de-83d0-fe92426810e9.jpg", CategoryId = categories[5].Id },
            new() { Name = "Arburg Plastik Enjeksiyon Makinesi 150 Ton", Description = "150 ton kapama kuvveti, servo motorlu, düşük çalışma saati.", Price = 620000, StockQuantity = 1, Condition = MachineCondition.VeryGood, ImageUrl = img + "e8026f03-4bd0-481a-b43e-68f9a1fb65b7.jpeg", CategoryId = categories[6].Id },
            new() { Name = "Engel Enjeksiyon Makinesi 200 Ton", Description = "200 ton, hidrolik sistemi yenilenmiş, üretimden çıkarılan hat.", Price = 780000, StockQuantity = 1, Condition = MachineCondition.Good, ImageUrl = img + "0d996b69-be21-4fa2-9aaf-c1abb8b525d3.jpg", CategoryId = categories[6].Id },
            new() { Name = "Haitian Enjeksiyon Makinesi 100 Ton", Description = "100 ton, ısıtıcı grubu ve hidrolik conta bakımı gerekiyor.", Price = 310000, StockQuantity = 2, Condition = MachineCondition.Bad, ImageUrl = img + "dce63844-7428-4bd2-82ea-e1e1d685d7aa.png", CategoryId = categories[6].Id }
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

        // Deneme için hazır müşteri hesabı
        var testEmail = "tester@machinemarket.com";
        if (await userManager.FindByEmailAsync(testEmail) == null)
        {
            var tester = new ApplicationUser
            {
                FullName = "Test Kullanıcı",
                UserName = testEmail,
                Email = testEmail,
                EmailConfirmed = true
            };

            var testResult = await userManager.CreateAsync(tester, "Tester123");
            if (testResult.Succeeded)
                await userManager.AddToRoleAsync(tester, "User");
        }
    }
}
