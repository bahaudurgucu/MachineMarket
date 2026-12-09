namespace MachineMarket.MVC.Models;

public class ProductReviewsDto
{
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<ReviewDto> Reviews { get; set; } = new();
    public bool CanReview { get; set; }
    public string? CannotReviewReason { get; set; }
}
