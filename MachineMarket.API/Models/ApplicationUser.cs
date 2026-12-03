using System;
using Microsoft.AspNetCore.Identity;

namespace MachineMarket.API.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = null!;
}
