using System;
using System.ComponentModel.DataAnnotations;
using MachineMarket.API.Models.Enums;

namespace MachineMarket.API.DTOs;

public class ProductRequestDto
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Range(0.01, 100000000)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    public MachineCondition Condition { get; set; }

    public string? ImageUrl { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}