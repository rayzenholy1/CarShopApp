using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarShopApp.Models;

public enum CarStatus
{
    Available = 0,
    Reserved  = 1,
    Sold      = 2
}

public enum OrderStatus
{
    Pending   = 0,
    Confirmed = 1,
    Completed = 2,
    Cancelled = 3
}

public class Car
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int Year { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [MaxLength(50)]
    public string? Color { get; set; }

    public int Mileage { get; set; }

    [MaxLength(100)]
    public string? FuelType { get; set; }

    [MaxLength(100)]
    public string? Transmission { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public CarStatus Status { get; set; } = CarStatus.Available;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class Order
{
    public int Id { get; set; }

    public string AppUserId { get; set; } = string.Empty;

    public AppUser? AppUser { get; set; }

    public int CarId { get; set; }

    public Car? Car { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
