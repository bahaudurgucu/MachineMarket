using System;

namespace MachineMarket.API.Services;

public class LocalImageStorageService : IImageStorageService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    private readonly IWebHostEnvironment _env;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LocalImageStorageService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
    {
        _env = env;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<(string? Url, string? Error)> SaveProductImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return (null, "Dosya seçilmedi.");

        if (file.Length > MaxFileSize)
            return (null, "Dosya 5 MB'dan büyük olamaz.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return (null, "Sadece jpg, png veya webp yüklenebilir.");

        var folder = Path.Combine(_env.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(folder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var request = _httpContextAccessor.HttpContext!.Request;
        var url = $"{request.Scheme}://{request.Host}/uploads/products/{fileName}";

        return (url, null);
    }
}