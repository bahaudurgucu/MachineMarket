using System;
using MachineMarket.API.DTOs;
using MachineMarket.API.Models;
using MachineMarket.API.Models.Enums;
using MachineMarket.API.Repositories;

namespace MachineMarket.API.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IReviewRepository _reviewRepository;

    public ProductService(
        IProductRepository productRepository,
        IRepository<Category> categoryRepository,
        IReviewRepository reviewRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _reviewRepository = reviewRepository;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync(
        int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, MachineCondition? condition)
    {
        var products = await _productRepository.GetFilteredProductsAsync(categoryId, search, minPrice, maxPrice, condition);
        var summaries = await _reviewRepository.GetRatingSummariesAsync();
        return products
            .Select(p => MapToDto(p, summaries.GetValueOrDefault(p.Id)))
            .ToList();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdWithCategoryAsync(id);
        if (product == null)
            return null;

        var summaries = await _reviewRepository.GetRatingSummariesAsync();
        return MapToDto(product, summaries.GetValueOrDefault(product.Id));
    }

    public async Task<ProductResponseDto?> CreateAsync(ProductRequestDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null)
            return null;

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            Condition = dto.Condition,
            ImageUrl = dto.ImageUrl,
            CategoryId = dto.CategoryId
        };

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();

        product.Category = category;
        return MapToDto(product);
    }

    public async Task<bool> UpdateAsync(int id, ProductRequestDto dto)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return false;

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null)
            return false;

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.Condition = dto.Condition;
        product.ImageUrl = dto.ImageUrl;
        product.CategoryId = dto.CategoryId;

        _productRepository.Update(product);
        await _productRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return false;

        _productRepository.Delete(product);
        await _productRepository.SaveChangesAsync();
        return true;
    }

    private static ProductResponseDto MapToDto(Product product, RatingSummary? rating = null)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Condition = product.Condition.ToString(),
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name,
            AverageRating = rating == null ? 0 : Math.Round(rating.Average, 1),
            ReviewCount = rating?.Count ?? 0
        };
    }
    public async Task<bool> HasOrdersAsync(int id)
    {
        return await _productRepository.HasOrdersAsync(id);
    }
}
