using System;
using System.Security.Claims;
using MachineMarket.API.DTOs;
using MachineMarket.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;


    [HttpGet]
    public async Task<ActionResult<CartResponseDto>> Get()
    {
        return Ok(await _cartService.GetCartAsync(UserId));
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartResponseDto>> AddItem(AddCartItemDto dto)
    {
        var error = await _cartService.AddItemAsync(UserId, dto);
        if (error != null)
            return BadRequest(error);

        return Ok(await _cartService.GetCartAsync(UserId));
    }


    [HttpPut("items/{productId}")]
    public async Task<ActionResult<CartResponseDto>> UpdateItem(int productId, UpdateCartItemDto dto)
    {
        var error = await _cartService.UpdateItemAsync(UserId, productId, dto.Quantity);
        if (error != null)
            return BadRequest(error);

        return Ok(await _cartService.GetCartAsync(UserId));
    }

    
    [HttpDelete("items/{productId}")]
    public async Task<ActionResult<CartResponseDto>> RemoveItem(int productId)
    {
        var error = await _cartService.RemoveItemAsync(UserId, productId);
        if (error != null)
            return BadRequest(error);

        return Ok(await _cartService.GetCartAsync(UserId));
    }
}
