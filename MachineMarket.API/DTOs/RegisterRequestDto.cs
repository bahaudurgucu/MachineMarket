using System;
using System.ComponentModel.DataAnnotations;

namespace MachineMarket.API.DTOs;

public class RegisterRequestDto
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required, RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    public string Email { get; set; } = null!;
    [Required, MinLength(6)]
    public string Password { get; set; } = null!;
}
