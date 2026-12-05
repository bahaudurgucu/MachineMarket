using System;
using MachineMarket.API.Models.Enums;

namespace MachineMarket.API.DTOs;

public class UpdateOrderStatusDto
{
    public OrderStatus Status { get; set; }
}
