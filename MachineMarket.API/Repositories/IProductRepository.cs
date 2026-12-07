using System;
using MachineMarket.API.Models;
using MachineMarket.API.Models.Enums;

namespace MachineMarket.API.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> GetFilteredProductsAsync(int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, MachineCondition? condition);

    Task<Product?> GetByIdWithCategoryAsync(int id);
    Task<bool> AnyByCategoryAsync(int categoryId);
    Task<bool> HasOrdersAsync(int productId);
}
