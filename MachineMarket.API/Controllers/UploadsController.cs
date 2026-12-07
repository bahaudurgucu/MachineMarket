using System;
using MachineMarket.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachineMarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UploadsController : ControllerBase
{
    private readonly IImageStorageService _imageStorage;

    public UploadsController(IImageStorageService imageStorage)
    {
        _imageStorage = imageStorage;
    }

    [HttpPost("product-image")]
    public async Task<IActionResult> UploadProductImage(IFormFile file)
    {
        var (url, error) = await _imageStorage.SaveProductImageAsync(file);
        if (error != null)
            return BadRequest(error);

        return Ok(new { url });
    }
}