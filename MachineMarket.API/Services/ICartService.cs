using System;
using MachineMarket.API.DTOs;

namespace MachineMarket.API.Services;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(string userId);
    Task<string?> AddItemAsync(string userId, AddCartItemDto dto);
    Task<string?> UpdateItemAsync(string userId, int productId, int quantity);
    Task<string?> RemoveItemAsync(string userId, int productId);
}
