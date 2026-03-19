using Microsoft.EntityFrameworkCore;
using CarShopApp.Data;
using CarShopApp.Models;

namespace CarShopApp.Repositories;

public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> GetAllAsync();
    Task<IReadOnlyList<Order>> GetByUserAsync(string userId);
    Task<Order?> GetByIdAsync(int id);
    Task<Order> AddAsync(Order order);
    Task UpdateAsync(Order order);
}

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _ctx;

    public OrderRepository(AppDbContext ctx) => _ctx = ctx;

    private IQueryable<Order> WithIncludes()
        => _ctx.Orders.Include(o => o.Car).Include(o => o.AppUser);

    public Task<IReadOnlyList<Order>> GetAllAsync()
        => WithIncludes().OrderByDescending(o => o.CreatedAt)
               .ToListAsync().ContinueWith(t => (IReadOnlyList<Order>)t.Result);

    public Task<IReadOnlyList<Order>> GetByUserAsync(string userId)
        => WithIncludes().Where(o => o.AppUserId == userId)
               .OrderByDescending(o => o.CreatedAt)
               .ToListAsync().ContinueWith(t => (IReadOnlyList<Order>)t.Result);

    public Task<Order?> GetByIdAsync(int id)
        => WithIncludes().FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Order> AddAsync(Order order)
    {
        _ctx.Orders.Add(order);
        await _ctx.SaveChangesAsync();
        return order;
    }

    public async Task UpdateAsync(Order order)
    {
        order.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync();
    }
}
