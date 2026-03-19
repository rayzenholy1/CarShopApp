using System.ComponentModel.DataAnnotations;

namespace CarShopApp.Models;

public class RegisterDto : IValidatableObject
{
    [Required][EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required][MinLength(3)][MaxLength(20)]
    [RegularExpression(@"^[a-zA-Z0-9_]+$")]
    public string UserName { get; set; } = string.Empty;

    [Required][MinLength(8)][MaxLength(64)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string ConfirmPassword { get; set; } = string.Empty;

    [MaxLength(100)] public string? FirstName { get; set; }
    [MaxLength(100)] public string? LastName  { get; set; }

    [Range(13, 120)]
    public int Age { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (Password != ConfirmPassword)
            yield return new ValidationResult(
                "ConfirmPassword must match Password.",
                new[] { nameof(ConfirmPassword) });
    }
}

public class LoginDto
{
    [Required][EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpires { get; set; }
    public UserResponseDto User { get; set; } = new();
}

public class UserResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName  { get; set; }
    public int Age { get; set; }
    public bool IsActive { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class CarCreateDto
{
    [Required][MaxLength(100)] public string Brand { get; set; } = string.Empty;
    [Required][MaxLength(100)] public string Model { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int Year { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [MaxLength(50)]  public string? Color        { get; set; }
    [Range(0, int.MaxValue)] public int Mileage  { get; set; }
    [MaxLength(100)] public string? FuelType     { get; set; }
    [MaxLength(100)] public string? Transmission { get; set; }
    [MaxLength(2000)] public string? Description { get; set; }
}

public class CarUpdateDto
{
    [MaxLength(100)] public string? Brand        { get; set; }
    [MaxLength(100)] public string? Model        { get; set; }
    [Range(1900, 2100)] public int? Year         { get; set; }
    [Range(0, double.MaxValue)] public decimal? Price { get; set; }
    [MaxLength(50)]  public string? Color        { get; set; }
    [Range(0, int.MaxValue)] public int? Mileage { get; set; }
    [MaxLength(100)] public string? FuelType     { get; set; }
    [MaxLength(100)] public string? Transmission { get; set; }
    [MaxLength(2000)] public string? Description { get; set; }
    public CarStatus? Status                     { get; set; }
}

public class CarResponseDto
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal Price { get; set; }
    public string? Color { get; set; }
    public int Mileage { get; set; }
    public string? FuelType { get; set; }
    public string? Transmission { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class OrderCreateDto
{
    [Required]
    public int CarId { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }
}

public class OrderResponseDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public int CarId { get; set; }
    public string CarTitle { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class UpdateOrderStatusDto
{
    [Required]
    public OrderStatus Status { get; set; }
}
