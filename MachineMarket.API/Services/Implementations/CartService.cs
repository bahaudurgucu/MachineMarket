using System;
using MachineMarket.API.DTOs;
using MachineMarket.API.Models;
using MachineMarket.API.Repositories;

namespace MachineMarket.API.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IRepository<CartItem> _cartItemRepository;
    private readonly IProductRepository _productRepository;

    public CartService(
        ICartRepository cartRepository,
        IRepository<CartItem> cartItemRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
        _productRepository = productRepository;
    }

    public async Task<CartResponseDto> GetCartAsync(string userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        return MapToDto(cart);
    }

    public async Task<string?> AddItemAsync(string userId, AddCartItemDto dto)
    {
        var product = await _productRepository.GetByIdAsync(dto.ProductId);
        if (product == null)
            return "Ürün bulunamadı.";

        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _cartRepository.AddAsync(cart);
        }

        var existing = cart.CartItems.FirstOrDefault(ci => ci.ProductId == dto.ProductId);
        var newQuantity = (existing?.Quantity ?? 0) + dto.Quantity;

        if (newQuantity > product.StockQuantity)
            return $"Stokta yeterli ürün yok. Mevcut stok: {product.StockQuantity}";

        if (existing == null)
            cart.CartItems.Add(new CartItem { ProductId = dto.ProductId, Quantity = dto.Quantity });
        else
            existing.Quantity = newQuantity;

        await _cartRepository.SaveChangesAsync();
        return null;
    }

    public async Task<string?> UpdateItemAsync(string userId, int productId, int quantity)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        var item = cart?.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
        if (item == null)
            return "Ürün sepette bulunamadı.";

        if (quantity > item.Product!.StockQuantity)
            return $"Stokta yeterli ürün yok. Mevcut stok: {item.Product.StockQuantity}";

        item.Quantity = quantity;
        await _cartRepository.SaveChangesAsync();
        return null;
    }

    public async Task<string?> RemoveItemAsync(string userId, int productId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        var item = cart?.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
        if (item == null)
            return "Ürün sepette bulunamadı.";

        _cartItemRepository.Delete(item);
        await _cartRepository.SaveChangesAsync();
        return null;
    }

    private static CartResponseDto MapToDto(Cart? cart)
    {
        if (cart == null)
            return new CartResponseDto();

        var items = cart.CartItems.Select(ci => new CartItemResponseDto
        {
            ProductId = ci.ProductId,
            ProductName = ci.Product!.Name,
            ImageUrl = ci.Product.ImageUrl,
            UnitPrice = ci.Product.Price,
            Quantity = ci.Quantity,
            LineTotal = ci.Product.Price * ci.Quantity
        }).ToList();

        return new CartResponseDto
        {
            Items = items,
            TotalAmount = items.Sum(i => i.LineTotal)
        };
    }
}
