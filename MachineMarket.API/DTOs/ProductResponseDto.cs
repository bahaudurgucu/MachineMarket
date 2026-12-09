using System;

namespace MachineMarket.API.DTOs;

public class ProductResponseDto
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
}