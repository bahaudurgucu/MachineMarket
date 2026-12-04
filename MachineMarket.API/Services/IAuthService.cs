using System;
using MachineMarket.API.DTOs;
using Microsoft.AspNetCore.Identity;

namespace MachineMarket.API.Services;

public interface IAuthService
{
    Task<IdentityResult> RegisterAsync(RegisterRequestDto registerRequestDto);
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginRequestDto);
}
