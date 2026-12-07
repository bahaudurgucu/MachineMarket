using System;
using MachineMarket.API.DTOs;
using MachineMarket.API.Models.Enums;

namespace MachineMarket.API.Services;

public interface IOrderService
{
    Task<(OrderResponseDto? Order, string? Error)> CreateOrderAsync(string userId, CreateOrderRequestDto dto);
    Task<List<OrderResponseDto>> GetUserOrdersAsync(string userId);
    Task<List<OrderResponseDto>> GetAllOrdersAsync();
    Task<string?> UpdateStatusAsync(int orderId, OrderStatus status);
}
