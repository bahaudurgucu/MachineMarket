using System;

namespace MachineMarket.MVC.Models;

public class OrderCreatedDto
{
    public string? Message { get; set; }
    public OrderDto? Order { get; set; }
}
