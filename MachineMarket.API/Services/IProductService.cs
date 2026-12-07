using System;
using MachineMarket.API.DTOs;
using MachineMarket.API.Models.Enums;

namespace MachineMarket.API.Services;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync(
        int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, MachineCondition? condition);

    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto?> CreateAsync(ProductRequestDto dto);
    Task<bool> UpdateAsync(int id, ProductRequestDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> HasOrdersAsync(int id);
}