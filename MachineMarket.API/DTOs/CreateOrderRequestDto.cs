using System;
using System.ComponentModel.DataAnnotations;

namespace MachineMarket.API.DTOs;

public class CreateOrderRequestDto
{
    [Required, MaxLength(100)]
    public string ContactName { get; set; } = null!;

    [Required, RegularExpression(@"^0?5\d{9}$")]
    public string ContactPhone { get; set; } = null!;

    [MaxLength(300)]
    public string? Note { get; set; }
}
