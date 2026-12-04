using System;
using System.ComponentModel.DataAnnotations;

namespace MachineMarket.API.DTOs;

public class LoginRequestDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = null!;
    [Required, MinLength(6)]
    public string Password { get; set; } = null!;
}
