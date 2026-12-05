using System;
using System.ComponentModel.DataAnnotations;

namespace MachineMarket.API.DTOs;

public class CategoryRequestDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = null!;
    
    [MaxLength(500)]
    public string? Description { get; set; }
}
