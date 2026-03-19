using Microsoft.AspNetCore.Identity;
using CarShopApp.Models;

namespace CarShopApp.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var db          = services.GetRequiredService<AppDbContext>();

        foreach (var role in new[] { "Admin", "Manager", "User" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await SeedUserAsync(userManager, "admin@carshop.com",   "admin",   "Admin",   "Owner",  "Admin123!", new[] { "Admin", "Manager", "User" });
        await SeedUserAsync(userManager, "manager@carshop.com", "manager", "Sales",   "Manager","Mngr1234!", new[] { "Manager", "User" });
        await SeedUserAsync(userManager, "user@carshop.com",    "buyer",   "Regular", "Buyer",  "User1234!", new[] { "User" });

        if (!db.Cars.Any())
        {
            db.Cars.AddRange(
                new Car { Brand = "Toyota",     Model = "Camry",   Year = 2022, Price = 28000, Color = "White",  Mileage = 15000, FuelType = "Gasoline",    Transmission = "Automatic", Status = CarStatus.Available },
                new Car { Brand = "BMW",        Model = "X5",      Year = 2021, Price = 65000, Color = "Black",  Mileage = 22000, FuelType = "Gasoline",    Transmission = "Automatic", Status = CarStatus.Available },
                new Car { Brand = "Volkswagen", Model = "Golf",    Year = 2023, Price = 25000, Color = "Silver", Mileage = 5000,  FuelType = "Diesel",      Transmission = "Manual",    Status = CarStatus.Available },
                new Car { Brand = "Tesla",      Model = "Model 3", Year = 2023, Price = 45000, Color = "Red",    Mileage = 8000,  FuelType = "Electric",    Transmission = "Automatic", Status = CarStatus.Available },
                new Car { Brand = "Ford",       Model = "Mustang", Year = 2020, Price = 35000, Color = "Blue",   Mileage = 30000, FuelType = "Gasoline",    Transmission = "Manual",    Status = CarStatus.Reserved  },
                new Car { Brand = "Audi",       Model = "A6",      Year = 2022, Price = 55000, Color = "Gray",   Mileage = 18000, FuelType = "Gasoline",    Transmission = "Automatic", Status = CarStatus.Available },
                new Car { Brand = "Hyundai",    Model = "Tucson",  Year = 2023, Price = 30000, Color = "White",  Mileage = 3000,  FuelType = "Hybrid",      Transmission = "Automatic", Status = CarStatus.Available },
                new Car { Brand = "Mercedes",   Model = "C-Class", Year = 2021, Price = 52000, Color = "Black",  Mileage = 25000, FuelType = "Gasoline",    Transmission = "Automatic", Status = CarStatus.Sold      }
            );
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedUserAsync(
        UserManager<AppUser> um, string email, string userName,
        string firstName, string lastName, string password, string[] roles)
    {
        if (await um.FindByEmailAsync(email) is not null) return;

        var user = new AppUser
        {
            Email = email, UserName = userName,
            FirstName = firstName, LastName = lastName,
            Age = 30, IsActive = true, EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await um.CreateAsync(user, password);
        if (result.Succeeded) await um.AddToRolesAsync(user, roles);
    }
}
