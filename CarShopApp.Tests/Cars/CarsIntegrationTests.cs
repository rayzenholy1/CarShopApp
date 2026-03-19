using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace CarShopApp.Tests.Cars;

public class CarsIntegrationTests : IClassFixture<CarShopWebFactory>
{
    private readonly CarShopWebFactory _factory;
    private readonly HttpClient        _client;

    public CarsIntegrationTests(CarShopWebFactory factory)
    {
        _factory = factory;
        _client  = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_Anonymous_Returns200WithCars()
    {
        var response = await _client.GetAsync("/api/cars");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var cars = await response.ReadAsAsync<JsonElement[]>();
        cars.Should().NotBeNull().And.NotBeEmpty();
    }

    [Fact]
    public async Task GetAll_FilterByBrand_ReturnsMatchingCars()
    {
        var response = await _client.GetAsync("/api/cars?brand=Toyota");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var cars = await response.ReadAsAsync<JsonElement[]>();
        cars!.Should().OnlyContain(c =>
            c.GetProperty("brand").GetString()!
             .Contains("Toyota", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetAll_FilterByMaxPrice_ReturnsAffordableCars()
    {
        var response = await _client.GetAsync("/api/cars?maxPrice=30000");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var cars = await response.ReadAsAsync<JsonElement[]>();
        cars!.Should().OnlyContain(c => c.GetProperty("price").GetDecimal() <= 30000);
    }

    [Fact]
    public async Task GetById_ExistingCar_Returns200()
    {
        var allResp = await _client.GetAsync("/api/cars");
        var all     = await allResp.ReadAsAsync<JsonElement[]>();
        var firstId = all![0].GetProperty("id").GetInt32();

        var response = await _client.GetAsync($"/api/cars/{firstId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var car = await response.ReadAsAsync<JsonElement>();
        car.GetProperty("id").GetInt32().Should().Be(firstId);
    }

    [Fact]
    public async Task GetById_NonExistentId_Returns404()
    {
        var response = await _client.GetAsync("/api/cars/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_AsAdmin_Returns201()
    {
        var token = await _client.GetTokenAsync("admin@test.com", "Admin123!");
        _client.SetBearerToken(token);

        var dto = new
        {
            brand = "Porsche", model = "911", year = 2023,
            price = 120000, color = "Yellow", mileage = 0,
            fuelType = "Gasoline", transmission = "Automatic"
        };

        var response = await _client.PostAsJsonAsync("/api/cars", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var car = await response.ReadAsAsync<JsonElement>();
        car.GetProperty("brand").GetString().Should().Be("Porsche");
        car.GetProperty("status").GetString().Should().Be("Available");
    }

    [Fact]
    public async Task Create_AsManager_Returns201()
    {
        var token = await _client.GetTokenAsync("manager@test.com", "Mngr1234!");
        _client.SetBearerToken(token);

        var response = await _client.PostAsJsonAsync("/api/cars", new
        {
            brand = "Kia", model = "Sportage", year = 2023,
            price = 28000, mileage = 0, fuelType = "Hybrid",
            transmission = "Automatic"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_AsUser_Returns403()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        var response = await _client.PostAsJsonAsync("/api/cars", new
        {
            brand = "Lada", model = "Niva", year = 2020, price = 5000, mileage = 50000
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Create_Anonymous_Returns401()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/cars", new
        {
            brand = "Test", model = "Car", year = 2020, price = 10000, mileage = 0
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Update_AsAdmin_Returns200()
    {
        var token = await _client.GetTokenAsync("admin@test.com", "Admin123!");
        _client.SetBearerToken(token);

        var allResp = await _client.GetAsync("/api/cars?brand=Toyota");
        var all     = await allResp.ReadAsAsync<JsonElement[]>();
        var id      = all![0].GetProperty("id").GetInt32();

        var response = await _client.PutAsJsonAsync($"/api/cars/{id}", new
        {
            price = 27500m, color = "Blue"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var car = await response.ReadAsAsync<JsonElement>();
        car.GetProperty("price").GetDecimal().Should().Be(27500m);
        car.GetProperty("color").GetString().Should().Be("Blue");
    }

    [Fact]
    public async Task Update_AsUser_Returns403()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        var response = await _client.PutAsJsonAsync("/api/cars/1", new { price = 999m });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Delete_AsAdmin_AvailableCar_Returns204()
    {
        var adminToken = await _client.GetTokenAsync("admin@test.com", "Admin123!");
        _client.SetBearerToken(adminToken);

        var createResp = await _client.PostAsJsonAsync("/api/cars", new
        {
            brand = "DeleteMe", model = "Car", year = 2020,
            price = 5000, mileage = 0
        });
        var created = await createResp.ReadAsAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt32();

        var response = await _client.DeleteAsync($"/api/cars/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Delete_NonExistentId_Returns404()
    {
        var token = await _client.GetTokenAsync("admin@test.com", "Admin123!");
        _client.SetBearerToken(token);

        var response = await _client.DeleteAsync("/api/cars/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_MissingRequiredField_Returns400()
    {
        var token = await _client.GetTokenAsync("admin@test.com", "Admin123!");
        _client.SetBearerToken(token);

        var response = await _client.PostAsJsonAsync("/api/cars", new
        {
            year = 2023, price = 10000, mileage = 0
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
