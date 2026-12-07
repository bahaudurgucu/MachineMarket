using System;
using MachineMarket.API.Models.Enums;

namespace MachineMarket.API.DTOs;

public class OrderResponseDto
{
    public int Id { get; set; }
    public string? CustomerName { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public List<OrderItemResponseDto> Items { get; set; } = new();
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Note { get; set; }
}
