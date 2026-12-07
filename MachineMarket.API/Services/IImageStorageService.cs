using System;

namespace MachineMarket.API.Services;

public interface IImageStorageService
{
    Task<(string? Url, string? Error)> SaveProductImageAsync(IFormFile file);
}