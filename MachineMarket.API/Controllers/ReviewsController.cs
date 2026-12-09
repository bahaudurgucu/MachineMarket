using System;
using System.Security.Claims;
using MachineMarket.API.DTOs;
using MachineMarket.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.API.Controllers;

[ApiController]
[Route("api")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    // Giriş yapılmamışsa null
    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET api/reviews  -> tüm yorumlar (sadece Admin)
    [HttpGet("reviews")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<ReviewResponseDto>>> GetAll()
    {
        return Ok(await _reviewService.GetAllAsync());
    }

    // GET api/reviews/mine  -> giriş yapan kullanıcının kendi yorumları
    [HttpGet("reviews/mine")]
    [Authorize]
    public async Task<ActionResult<List<ReviewResponseDto>>> GetMine()
    {
        return Ok(await _reviewService.GetMineAsync(UserId!));
    }

    // GET api/products/5/reviews  -> herkese açık
    [HttpGet("products/{productId}/reviews")]
    public async Task<ActionResult<ProductReviewsDto>> GetByProduct(int productId)
    {
        var result = await _reviewService.GetProductReviewsAsync(productId, UserId);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    // POST api/products/5/reviews  -> giriş şart, teslim edilmiş sipariş şart
    [HttpPost("products/{productId}/reviews")]
    [Authorize]
    public async Task<IActionResult> Create(int productId, CreateReviewDto dto)
    {
        var (review, error) = await _reviewService.CreateAsync(productId, UserId!, dto);
        if (error != null)
            return BadRequest(error);

        return Ok(review);
    }

    // PUT api/reviews/7  -> sadece yorumun sahibi düzenleyebilir
    [HttpPut("reviews/{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, CreateReviewDto dto)
    {
        var result = await _reviewService.UpdateAsync(id, UserId!, dto);

        return result switch
        {
            UpdateReviewResult.NotFound => NotFound(),
            UpdateReviewResult.Forbidden => Forbid(),
            _ => NoContent()
        };
    }

    // DELETE api/reviews/7  -> sahibi veya Admin
    [HttpDelete("reviews/{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _reviewService.DeleteAsync(id, UserId!, User.IsInRole("Admin"));

        return result switch
        {
            DeleteReviewResult.NotFound => NotFound(),
            DeleteReviewResult.Forbidden => Forbid(),
            _ => NoContent()
        };
    }
}
