using System;
using MachineMarket.API.Data;
using MachineMarket.API.Models;
using MachineMarket.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace MachineMarket.API.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Review>> GetByProductIdAsync(int productId)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Review>> GetAllWithDetailsAsync()
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Product)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Review>> GetByUserIdAsync(string userId)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Product)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Review?> GetByProductAndUserAsync(int productId, string userId)
    {
        return await _context.Reviews
            .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == userId);
    }

    // Kullanıcı bu ürünü sipariş etmiş ve sipariş "Teslim edildi" durumuna gelmiş mi
    public async Task<bool> HasDeliveredOrderAsync(string userId, int productId)
    {
        return await _context.OrderItems.AnyAsync(oi =>
            oi.ProductId == productId &&
            oi.Order!.UserId == userId &&
            oi.Order.Status == OrderStatus.Delivered);
    }

    public async Task<Dictionary<int, RatingSummary>> GetRatingSummariesAsync()
    {
        return await _context.Reviews
            .GroupBy(r => r.ProductId)
            .Select(g => new { ProductId = g.Key, Average = g.Average(r => r.Rating), Count = g.Count() })
            .ToDictionaryAsync(x => x.ProductId, x => new RatingSummary(x.Average, x.Count));
    }
}
