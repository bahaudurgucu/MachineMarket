using System;
using System.ComponentModel.DataAnnotations;

namespace MachineMarket.API.DTOs;

public class UpdateCartItemDto
{
    [Range(1, 1000)]
    public int Quantity { get; set; }
}
