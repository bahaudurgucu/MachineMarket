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
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequestDto dto)
    {
        var (order, error) = await _orderService.CreateOrderAsync(UserId, dto);
        if (error != null)
            return BadRequest(error);

        return Ok(new { message = "Siparişiniz alındı.", order });
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseDto>>> GetMine()
    {
        return Ok(await _orderService.GetUserOrdersAsync(UserId));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetAll()
    {
        return Ok(await _orderService.GetAllOrdersAsync());
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto dto)
    {
        var error = await _orderService.UpdateStatusAsync(id, dto.Status);
        if (error != null)
            return BadRequest(error);

        return NoContent();
    }
}
