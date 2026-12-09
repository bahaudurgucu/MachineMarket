using System;

namespace MachineMarket.API.DTOs;

public class ProductReviewsDto
{
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<ReviewResponseDto> Reviews { get; set; } = new();

    // Giriş yapmış kullanıcı şu an yorum yapabilir mi, yapamıyorsa neden
    public bool CanReview { get; set; }
    public string? CannotReviewReason { get; set; }
}
