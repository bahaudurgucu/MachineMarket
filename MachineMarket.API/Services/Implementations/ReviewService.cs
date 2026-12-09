using System;
using MachineMarket.API.DTOs;
using MachineMarket.API.Models;
using MachineMarket.API.Repositories;

namespace MachineMarket.API.Services;

public class ReviewService : IReviewService
{
    private const string NotDeliveredMessage =
        "Yorum yapabilmek için bu ürünü sipariş edip teslim almış olmalısın.";
    private const string AlreadyReviewedMessage = "Bu ürüne zaten yorum yaptın.";

    private readonly IReviewRepository _reviewRepository;
    private readonly IRepository<Product> _productRepository;

    public ReviewService(IReviewRepository reviewRepository, IRepository<Product> productRepository)
    {
        _reviewRepository = reviewRepository;
        _productRepository = productRepository;
    }

    public async Task<List<ReviewResponseDto>> GetAllAsync()
    {
        var reviews = await _reviewRepository.GetAllWithDetailsAsync();
        return reviews.Select(r => MapToDto(r, null)).ToList();
    }

    public async Task<List<ReviewResponseDto>> GetMineAsync(string userId)
    {
        var reviews = await _reviewRepository.GetByUserIdAsync(userId);
        return reviews.Select(r => MapToDto(r, userId)).ToList();
    }

    public async Task<ProductReviewsDto?> GetProductReviewsAsync(int productId, string? userId)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            return null;

        var reviews = await _reviewRepository.GetByProductIdAsync(productId);

        var dto = new ProductReviewsDto
        {
            ReviewCount = reviews.Count,
            AverageRating = reviews.Count == 0 ? 0 : Math.Round(reviews.Average(r => r.Rating), 1),
            Reviews = reviews.Select(r => MapToDto(r, userId)).ToList()
        };

        // Yorum yapabilir mi?
        if (userId == null)
        {
            dto.CanReview = false;
            dto.CannotReviewReason = "Yorum yapmak için giriş yapmalısın.";
        }
        else if (reviews.Any(r => r.UserId == userId))
        {
            dto.CanReview = false;
            dto.CannotReviewReason = AlreadyReviewedMessage;
        }
        else if (!await _reviewRepository.HasDeliveredOrderAsync(userId, productId))
        {
            dto.CanReview = false;
            dto.CannotReviewReason = NotDeliveredMessage;
        }
        else
        {
            dto.CanReview = true;
        }

        return dto;
    }

    public async Task<(ReviewResponseDto? Review, string? Error)> CreateAsync(
        int productId, string userId, CreateReviewDto dto)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            return (null, "Ürün bulunamadı.");

        // İş kuralı: sadece ürünü sipariş edip teslim alanlar yorum yapabilir
        if (!await _reviewRepository.HasDeliveredOrderAsync(userId, productId))
            return (null, NotDeliveredMessage);

        if (await _reviewRepository.GetByProductAndUserAsync(productId, userId) != null)
            return (null, AlreadyReviewedMessage);

        var review = new Review
        {
            ProductId = productId,
            UserId = userId,
            Rating = dto.Rating,
            Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review);
        await _reviewRepository.SaveChangesAsync();

        var created = (await _reviewRepository.GetByProductIdAsync(productId))
            .First(r => r.Id == review.Id);

        return (MapToDto(created, userId), null);
    }

    public async Task<UpdateReviewResult> UpdateAsync(int reviewId, string userId, CreateReviewDto dto)
    {
        var review = await _reviewRepository.GetByIdAsync(reviewId);
        if (review == null)
            return UpdateReviewResult.NotFound;

        // Yorumu sadece sahibi düzenleyebilir
        if (review.UserId != userId)
            return UpdateReviewResult.Forbidden;

        review.Rating = dto.Rating;
        review.Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim();

        _reviewRepository.Update(review);
        await _reviewRepository.SaveChangesAsync();
        return UpdateReviewResult.Updated;
    }

    public async Task<DeleteReviewResult> DeleteAsync(int reviewId, string userId, bool isAdmin)
    {
        var review = await _reviewRepository.GetByIdAsync(reviewId);
        if (review == null)
            return DeleteReviewResult.NotFound;

        // Yorumu sadece sahibi veya Admin silebilir
        if (review.UserId != userId && !isAdmin)
            return DeleteReviewResult.Forbidden;

        _reviewRepository.Delete(review);
        await _reviewRepository.SaveChangesAsync();
        return DeleteReviewResult.Deleted;
    }

    private static ReviewResponseDto MapToDto(Review review, string? currentUserId)
    {
        return new ReviewResponseDto
        {
            Id = review.Id,
            ProductId = review.ProductId,
            ProductName = review.Product?.Name,
            UserName = review.User?.FullName ?? "Kullanıcı",
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt,
            IsMine = currentUserId != null && review.UserId == currentUserId
        };
    }
}
