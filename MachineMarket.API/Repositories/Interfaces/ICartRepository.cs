using System;
using MachineMarket.API.Models;

namespace MachineMarket.API.Repositories;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> GetByUserIdAsync(string userId);
}
