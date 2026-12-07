using System;
using MachineMarket.API.DTOs;
using MachineMarket.API.Models;
using MachineMarket.API.Models.Enums;
using MachineMarket.API.Repositories;

namespace MachineMarket.API.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IRepository<CartItem> _cartItemRepository;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IRepository<CartItem> cartItemRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
    }

    public async Task<(OrderResponseDto? Order, string? Error)> CreateOrderAsync(string userId, CreateOrderRequestDto dto)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null || !cart.CartItems.Any())
            return (null, "Sepetiniz boş.");

        foreach (var item in cart.CartItems)
        {
            if (item.Quantity > item.Product!.StockQuantity)
                return (null, $"'{item.Product.Name}' için yeterli stok yok. Mevcut stok: {item.Product.StockQuantity}");
        }

        var order = new Order
        {
            UserId = userId,
            Status = OrderStatus.Pending,
            ContactName = dto.ContactName,
            ContactPhone = dto.ContactPhone,
            Note = dto.Note
        };

        foreach (var item in cart.CartItems)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product!.Price
            });

            item.Product.StockQuantity -= item.Quantity;
        }

        order.TotalAmount = order.OrderItems.Sum(oi => oi.UnitPrice * oi.Quantity);

        foreach (var item in cart.CartItems.ToList())
            _cartItemRepository.Delete(item);

        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();

        var saved = await _orderRepository.GetByIdWithDetailsAsync(order.Id);
        return (MapToDto(saved!), null);
    }

    public async Task<List<OrderResponseDto>> GetUserOrdersAsync(string userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllWithDetailsAsync();
        return orders.Select(MapToDto).ToList();
    }

    public async Task<string?> UpdateStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);
        if (order == null)
            return "Sipariş bulunamadı.";

        if (order.Status == OrderStatus.Cancelled)
            return "İptal edilmiş siparişin durumu değiştirilemez.";

        if (status == OrderStatus.Cancelled)
        {
            foreach (var item in order.OrderItems)
                item.Product!.StockQuantity += item.Quantity;
        }

        order.Status = status;
        await _orderRepository.SaveChangesAsync();
        return null;
    }

    private static OrderResponseDto MapToDto(Order order)
    {
        return new OrderResponseDto
        {
            Id = order.Id,
            CustomerName = order.User?.FullName,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            ContactName = order.ContactName,
            ContactPhone = order.ContactPhone,
            Note = order.Note,
            Items = order.OrderItems.Select(oi => new OrderItemResponseDto
            {
                ProductId = oi.ProductId,
                ProductName = oi.Product!.Name,
                UnitPrice = oi.UnitPrice,
                Quantity = oi.Quantity,
                LineTotal = oi.UnitPrice * oi.Quantity
            }).ToList()
        };
    }
}
