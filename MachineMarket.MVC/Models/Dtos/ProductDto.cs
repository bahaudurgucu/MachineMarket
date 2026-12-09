using System;

namespace MachineMarket.MVC.Models;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Condition { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }

    // Ekranda gösterilecek durum yazısı ve rengi
    public string ConditionText => Condition switch
    {
        "Bad" => "Kötü",
        "Good" => "İyi",
        "VeryGood" => "Çok İyi",
        _ => Condition
    };

    public string ConditionClass => Condition switch
    {
        "Bad" => "bg-danger",
        "Good" => "bg-warning text-dark",
        "VeryGood" => "bg-success",
        _ => "bg-secondary"
    };
}
