using System;
using MachineMarket.API.Models;

namespace MachineMarket.API.Services;

public interface IJwtTokenService
{
    string CreateToken(ApplicationUser user, IList<string> roles);
}
