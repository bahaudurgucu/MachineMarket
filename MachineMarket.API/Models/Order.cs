using System;
using MachineMarket.API.Models.Enums;

namespace MachineMarket.API.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser? User { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Note { get; set; }
}
