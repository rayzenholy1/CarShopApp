using CarShopApp.Exceptions;
using CarShopApp.Models;
using CarShopApp.Repositories;

namespace CarShopApp.Services;

public interface ICarService
{
    Task<IReadOnlyList<CarResponseDto>> GetAllAsync(string? brand, string? fuelType, decimal? maxPrice, CarStatus? status);
    Task<CarResponseDto> GetByIdAsync(int id);
    Task<CarResponseDto> CreateAsync(CarCreateDto dto);
    Task<CarResponseDto> UpdateAsync(int id, CarUpdateDto dto);
    Task DeleteAsync(int id);
}

public class CarService : ICarService
{
    private readonly ICarRepository _repo;

    public CarService(ICarRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<CarResponseDto>> GetAllAsync(
        string? brand, string? fuelType, decimal? maxPrice, CarStatus? status)
    {
        var cars = await _repo.GetAllAsync(brand, fuelType, maxPrice, status);
        return cars.Select(MapToDto).ToList();
    }

    public async Task<CarResponseDto> GetByIdAsync(int id)
    {
        var car = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Car {id} not found.");
        return MapToDto(car);
    }

    public async Task<CarResponseDto> CreateAsync(CarCreateDto dto)
    {
        var car = new Car
        {
            Brand = dto.Brand, Model = dto.Model, Year = dto.Year,
            Price = dto.Price, Color = dto.Color, Mileage = dto.Mileage,
            FuelType = dto.FuelType, Transmission = dto.Transmission,
            Description = dto.Description, Status = CarStatus.Available,
            CreatedAt = DateTime.UtcNow
        };
        return MapToDto(await _repo.AddAsync(car));
    }

    public async Task<CarResponseDto> UpdateAsync(int id, CarUpdateDto dto)
    {
        var car = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Car {id} not found.");

        if (dto.Brand        is not null) car.Brand        = dto.Brand;
        if (dto.Model        is not null) car.Model        = dto.Model;
        if (dto.Year.HasValue)            car.Year         = dto.Year.Value;
        if (dto.Price.HasValue)           car.Price        = dto.Price.Value;
        if (dto.Color        is not null) car.Color        = dto.Color;
        if (dto.Mileage.HasValue)         car.Mileage      = dto.Mileage.Value;
        if (dto.FuelType     is not null) car.FuelType     = dto.FuelType;
        if (dto.Transmission is not null) car.Transmission = dto.Transmission;
        if (dto.Description  is not null) car.Description  = dto.Description;
        if (dto.Status.HasValue)          car.Status       = dto.Status.Value;

        await _repo.UpdateAsync(car);
        return MapToDto(car);
    }

    public async Task DeleteAsync(int id)
    {
        var car = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Car {id} not found.");

        if (car.Status == CarStatus.Reserved || car.Status == CarStatus.Sold)
            throw new ConflictException("Cannot delete a reserved or sold car.");

        await _repo.DeleteAsync(car);
    }

    private static CarResponseDto MapToDto(Car c) => new()
    {
        Id = c.Id, Brand = c.Brand, Model = c.Model, Year = c.Year,
        Price = c.Price, Color = c.Color, Mileage = c.Mileage,
        FuelType = c.FuelType, Transmission = c.Transmission,
        Description = c.Description, Status = c.Status.ToString(),
        CreatedAt = c.CreatedAt, UpdatedAt = c.UpdatedAt
    };
}
