using System;
using MachineMarket.API.DTOs;

namespace MachineMarket.API.Services;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(int id);
    Task<CategoryResponseDto> CreateAsync(CategoryRequestDto dto);
    Task<bool> UpdateAsync(int id, CategoryRequestDto dto);
    Task<bool> HasProductsAsync(int id);
    Task<bool> DeleteAsync(int id);
}
