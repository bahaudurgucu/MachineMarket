using System;
using MachineMarket.API.DTOs;

namespace MachineMarket.API.Services;

public enum DeleteReviewResult
{
    Deleted,
    NotFound,
    Forbidden
}

public enum UpdateReviewResult
{
    Updated,
    NotFound,
    Forbidden
}

public interface IReviewService
{
    Task<List<ReviewResponseDto>> GetAllAsync();
    Task<List<ReviewResponseDto>> GetMineAsync(string userId);
    Task<ProductReviewsDto?> GetProductReviewsAsync(int productId, string? userId);
    Task<(ReviewResponseDto? Review, string? Error)> CreateAsync(int productId, string userId, CreateReviewDto dto);
    Task<UpdateReviewResult> UpdateAsync(int reviewId, string userId, CreateReviewDto dto);
    Task<DeleteReviewResult> DeleteAsync(int reviewId, string userId, bool isAdmin);
}
