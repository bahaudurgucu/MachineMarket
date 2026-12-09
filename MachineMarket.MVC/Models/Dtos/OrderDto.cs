using System;

namespace MachineMarket.MVC.Models;

public class OrderDto
{
    public int Id { get; set; }
    public string? CustomerName { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Note { get; set; }

    public string StatusText => Status switch
    {
        "Pending" => "Beklemede",
        "Preparing" => "Hazırlanıyor",
        "Shipped" => "Kargoda",
        "Delivered" => "Teslim edildi",
        "Cancelled" => "İptal edildi",
        _ => Status
    };

    public string StatusClass => Status switch
    {
        "Pending" => "bg-warning text-dark",
        "Preparing" => "bg-info text-dark",
        "Shipped" => "bg-primary",
        "Delivered" => "bg-success",
        "Cancelled" => "bg-danger",
        _ => "bg-secondary"
    };
}
