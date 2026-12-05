using System;
using MachineMarket.API.Models;

namespace MachineMarket.API.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<List<Order>> GetByUserIdAsync(string userId);
    Task<List<Order>> GetAllWithDetailsAsync();
    Task<Order?> GetByIdWithDetailsAsync(int id);
}
