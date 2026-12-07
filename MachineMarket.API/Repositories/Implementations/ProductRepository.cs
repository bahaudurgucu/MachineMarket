using System;
using MachineMarket.API.Data;
using MachineMarket.API.Models;
using MachineMarket.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace MachineMarket.API.Repositories;

public class ProductRepository : Repository<Product> , IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
        
    }

    public async Task<List<Product>> GetFilteredProductsAsync(int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, MachineCondition? condition)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice);

        if (condition.HasValue)
            query = query.Where(p => p.Condition == condition);

        return await query.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<Product?> GetByIdWithCategoryAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
    
    public async Task<bool> AnyByCategoryAsync(int categoryId)
    {
        return await _context.Products.AnyAsync(p => p.CategoryId == categoryId);
    }
    public async Task<bool> HasOrdersAsync(int productId)
    {
        return await _context.OrderItems.AnyAsync(oi => oi.ProductId == productId);
    }
}
