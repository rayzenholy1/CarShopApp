using Microsoft.EntityFrameworkCore;
using CarShopApp.Data;
using CarShopApp.Models;

namespace CarShopApp.Repositories;

public interface ICarRepository
{
    Task<IReadOnlyList<Car>> GetAllAsync(string? brand, string? fuelType, decimal? maxPrice, CarStatus? status);
    Task<Car?> GetByIdAsync(int id);
    Task<Car> AddAsync(Car car);
    Task UpdateAsync(Car car);
    Task DeleteAsync(Car car);
}

public class CarRepository : ICarRepository
{
    private readonly AppDbContext _ctx;

    public CarRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<IReadOnlyList<Car>> GetAllAsync(
        string? brand, string? fuelType, decimal? maxPrice, CarStatus? status)
    {
        var q = _ctx.Cars.AsQueryable();
        if (!string.IsNullOrEmpty(brand))    q = q.Where(c => c.Brand.Contains(brand));
        if (!string.IsNullOrEmpty(fuelType)) q = q.Where(c => c.FuelType == fuelType);
        if (maxPrice.HasValue)               q = q.Where(c => c.Price <= maxPrice.Value);
        if (status.HasValue)                 q = q.Where(c => c.Status == status.Value);
        return await q.OrderBy(c => c.Brand).ThenBy(c => c.Model).ToListAsync();
    }

    public Task<Car?> GetByIdAsync(int id)
        => _ctx.Cars.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Car> AddAsync(Car car)
    {
        _ctx.Cars.Add(car);
        await _ctx.SaveChangesAsync();
        return car;
    }

    public async Task UpdateAsync(Car car)
    {
        car.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(Car car)
    {
        _ctx.Cars.Remove(car);
        await _ctx.SaveChangesAsync();
    }
}
