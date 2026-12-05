using System;
using System.ComponentModel.DataAnnotations;

namespace MachineMarket.API.DTOs;

public class CartItemResponseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    
    [Range(1, 1000)]
    public int Quantity { get; set; }
    public decimal LineTotal { get; set;}
}
