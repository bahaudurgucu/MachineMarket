using System;
using MachineMarket.API.Models;

namespace MachineMarket.API.Repositories;

// Bir ürünün ortalama puanı ve yorum sayısı
public record RatingSummary(double Average, int Count);

public interface IReviewRepository : IRepository<Review>
{
    Task<List<Review>> GetByProductIdAsync(int productId);
    Task<List<Review>> GetAllWithDetailsAsync();
    Task<List<Review>> GetByUserIdAsync(string userId);
    Task<Review?> GetByProductAndUserAsync(int productId, string userId);
    Task<bool> HasDeliveredOrderAsync(string userId, int productId);
    Task<Dictionary<int, RatingSummary>> GetRatingSummariesAsync();
}
