using System;
using MachineMarket.API.Data;
using MachineMarket.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MachineMarket.API.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context)
    {
    }

    private IQueryable<Order> WithDetails()
    {
        return _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product);
    }

    public async Task<List<Order>> GetByUserIdAsync(string userId)
    {
        return await WithDetails()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<List<Order>> GetAllWithDetailsAsync()
    {
        return await WithDetails()
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order?> GetByIdWithDetailsAsync(int id)
    {
        return await WithDetails().FirstOrDefaultAsync(o => o.Id == id);
    }
}
