using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CarShopApp.Data;
using CarShopApp.Models;

namespace CarShopApp.Tests;

public class CarShopWebFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(o =>
                o.UseInMemoryDatabase("CarShopTestDb_" + Guid.NewGuid()));

            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db          = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            db.Database.EnsureCreated();

            SeedTestDataAsync(roleManager, userManager, db).GetAwaiter().GetResult();
        });
    }

    private static async Task SeedTestDataAsync(
        RoleManager<IdentityRole> roleManager,
        UserManager<AppUser> userManager,
        AppDbContext db)
    {
        foreach (var role in new[] { "Admin", "Manager", "User" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await CreateUser(userManager, "admin@test.com",   "testadmin",   "Admin123!", new[] { "Admin",   "User" });
        await CreateUser(userManager, "manager@test.com", "testmanager", "Mngr1234!", new[] { "Manager", "User" });
        await CreateUser(userManager, "user@test.com",    "testuser",    "User1234!", new[] { "User" });

        db.Cars.AddRange(
            new Car { Brand = "Toyota", Model = "Camry",   Year = 2022, Price = 28000, Status = CarStatus.Available, CreatedAt = DateTime.UtcNow },
            new Car { Brand = "BMW",    Model = "X5",      Year = 2021, Price = 65000, Status = CarStatus.Available, CreatedAt = DateTime.UtcNow },
            new Car { Brand = "Ford",   Model = "Mustang", Year = 2020, Price = 35000, Status = CarStatus.Reserved,  CreatedAt = DateTime.UtcNow },
            new Car { Brand = "Tesla",  Model = "Model 3", Year = 2023, Price = 45000, Status = CarStatus.Sold,      CreatedAt = DateTime.UtcNow }
        );
        await db.SaveChangesAsync();
    }

    private static async Task CreateUser(
        UserManager<AppUser> um, string email, string userName, string password, string[] roles)
    {
        var user = new AppUser
        {
            Email = email, UserName = userName, FirstName = "Test", LastName = "User",
            Age = 25, IsActive = true, EmailConfirmed = true, CreatedAt = DateTime.UtcNow
        };
        var r = await um.CreateAsync(user, password);
        if (r.Succeeded) await um.AddToRolesAsync(user, roles);
    }
}

public static class HttpClientExtensions
{
    private static readonly JsonSerializerOptions JsonOpts =
        new() { PropertyNameCaseInsensitive = true };

    public static async Task<string> GetTokenAsync(
        this HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email, password });
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("accessToken").GetString()!;
    }

    public static void SetBearerToken(this HttpClient client, string token)
        => client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

    public static async Task<T?> ReadAsAsync<T>(this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(content, JsonOpts);
    }
}
