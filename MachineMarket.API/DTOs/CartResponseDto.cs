using System;

namespace MachineMarket.API.DTOs;

public class CartResponseDto
{
    public List<CartItemResponseDto> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
}
