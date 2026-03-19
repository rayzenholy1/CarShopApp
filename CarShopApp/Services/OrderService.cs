using CarShopApp.Exceptions;
using CarShopApp.Models;
using CarShopApp.Repositories;

namespace CarShopApp.Services;

public interface IOrderService
{
    Task<IReadOnlyList<OrderResponseDto>> GetAllAsync();
    Task<IReadOnlyList<OrderResponseDto>> GetMyOrdersAsync(string userId);
    Task<OrderResponseDto> GetByIdAsync(int id, string userId, bool isAdmin);
    Task<OrderResponseDto> CreateAsync(OrderCreateDto dto, string userId);
    Task<OrderResponseDto> UpdateStatusAsync(int id, OrderStatus status, string userId, bool isAdmin);
    Task CancelAsync(int id, string userId, bool isAdmin);
}

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly ICarRepository   _carRepo;

    public OrderService(IOrderRepository orderRepo, ICarRepository carRepo)
    {
        _orderRepo = orderRepo; _carRepo = carRepo;
    }

    public async Task<IReadOnlyList<OrderResponseDto>> GetAllAsync()
        => (await _orderRepo.GetAllAsync()).Select(MapToDto).ToList();

    public async Task<IReadOnlyList<OrderResponseDto>> GetMyOrdersAsync(string userId)
        => (await _orderRepo.GetByUserAsync(userId)).Select(MapToDto).ToList();

    public async Task<OrderResponseDto> GetByIdAsync(int id, string userId, bool isAdmin)
    {
        var order = await _orderRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Order {id} not found.");

        if (!isAdmin && order.AppUserId != userId)
            throw new ForbiddenException("Access denied.");

        return MapToDto(order);
    }

    public async Task<OrderResponseDto> CreateAsync(OrderCreateDto dto, string userId)
    {
        var car = await _carRepo.GetByIdAsync(dto.CarId)
            ?? throw new KeyNotFoundException($"Car {dto.CarId} not found.");

        if (car.Status != CarStatus.Available)
            throw new ConflictException($"Car is not available (current status: {car.Status}).");

        car.Status = CarStatus.Reserved;
        await _carRepo.UpdateAsync(car);

        var order = new Order
        {
            AppUserId  = userId, CarId = dto.CarId,
            TotalPrice = car.Price, Status = OrderStatus.Pending,
            Notes = dto.Notes, CreatedAt = DateTime.UtcNow
        };

        return MapToDto(await _orderRepo.AddAsync(order));
    }

    public async Task<OrderResponseDto> UpdateStatusAsync(
        int id, OrderStatus status, string userId, bool isAdmin)
    {
        var order = await _orderRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Order {id} not found.");

        if (!isAdmin && order.AppUserId != userId)
            throw new ForbiddenException("Access denied.");

        if (order.Status == OrderStatus.Cancelled)
            throw new ConflictException("Cannot update a cancelled order.");

        var car = order.Car!;

        if (status == OrderStatus.Completed)
            car.Status = CarStatus.Sold;

        if (status == OrderStatus.Cancelled)
            car.Status = CarStatus.Available;

        if (car.Status != order.Car!.Status)
            await _carRepo.UpdateAsync(car);

        order.Status = status;
        await _orderRepo.UpdateAsync(order);

        return MapToDto(order);
    }

    public async Task CancelAsync(int id, string userId, bool isAdmin)
        => await UpdateStatusAsync(id, OrderStatus.Cancelled, userId, isAdmin);

    private static OrderResponseDto MapToDto(Order o) => new()
    {
        Id         = o.Id,
        UserId     = o.AppUserId,
        UserEmail  = o.AppUser?.Email ?? string.Empty,
        CarId      = o.CarId,
        CarTitle   = o.Car is not null ? $"{o.Car.Brand} {o.Car.Model} ({o.Car.Year})" : string.Empty,
        TotalPrice = o.TotalPrice,
        Status     = o.Status.ToString(),
        Notes      = o.Notes,
        CreatedAt  = o.CreatedAt,
        UpdatedAt  = o.UpdatedAt
    };
}
