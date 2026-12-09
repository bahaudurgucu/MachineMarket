using System;
using System.ComponentModel.DataAnnotations;

namespace MachineMarket.API.DTOs;

public class CreateReviewDto
{
    [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
    public int Rating { get; set; }

    [MaxLength(500, ErrorMessage = "Yorum en fazla 500 karakter olabilir.")]
    public string? Comment { get; set; }
}
