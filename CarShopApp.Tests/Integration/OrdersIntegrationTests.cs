using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace CarShopApp.Tests.Integration;

public class OrdersIntegrationTests : IClassFixture<CarShopWebFactory>
{
    private readonly CarShopWebFactory _factory;
    private readonly HttpClient        _client;

    public OrdersIntegrationTests(CarShopWebFactory factory)
    {
        _factory = factory;
        _client  = factory.CreateClient();
    }

    private async Task<int> GetAvailableCarIdAsync()
    {
        var resp = await _client.GetAsync("/api/cars?status=0");
        var cars = await resp.ReadAsAsync<JsonElement[]>();
        return cars![0].GetProperty("id").GetInt32();
    }

    [Fact]
    public async Task GetAll_AsAdmin_Returns200WithOrders()
    {
        var token = await _client.GetTokenAsync("admin@test.com", "Admin123!");
        _client.SetBearerToken(token);

        var response = await _client.GetAsync("/api/orders");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var orders = await response.ReadAsAsync<JsonElement[]>();
        orders.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAll_AsUser_Returns403()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        var response = await _client.GetAsync("/api/orders");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetAll_Anonymous_Returns401()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/orders");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateOrder_AsUser_AvailableCar_Returns201()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        var carId    = await GetAvailableCarIdAsync();
        var response = await _client.PostAsJsonAsync("/api/orders",
            new { carId, notes = "Integration test order" });

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var order = await response.ReadAsAsync<JsonElement>();
        order.GetProperty("carId").GetInt32().Should().Be(carId);
        order.GetProperty("status").GetString().Should().Be("Pending");
        order.GetProperty("totalPrice").GetDecimal().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateOrder_CarAlreadyReserved_Returns409()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        var allResp = await _client.GetAsync("/api/cars?status=1");
        var cars    = await allResp.ReadAsAsync<JsonElement[]>();

        if (cars is null || cars.Length == 0)
        {
            return;
        }

        var reservedId = cars[0].GetProperty("id").GetInt32();
        var response   = await _client.PostAsJsonAsync("/api/orders",
            new { carId = reservedId });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetMyOrders_ReturnsOnlyOwnOrders()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        await _client.PostAsJsonAsync("/api/orders",
            new { carId = await GetAvailableCarIdAsync() });

        var response = await _client.GetAsync("/api/orders/my");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var orders = await response.ReadAsAsync<JsonElement[]>();
        orders.Should().NotBeNull();
        orders!.Should().OnlyContain(o =>
            o.GetProperty("userEmail").GetString() == "user@test.com");
    }

    [Fact]
    public async Task GetOrderById_Owner_Returns200()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        var carId       = await GetAvailableCarIdAsync();
        var createResp  = await _client.PostAsJsonAsync("/api/orders", new { carId });
        var created     = await createResp.ReadAsAsync<JsonElement>();
        var orderId     = created.GetProperty("id").GetInt32();

        var response = await _client.GetAsync($"/api/orders/{orderId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var order = await response.ReadAsAsync<JsonElement>();
        order.GetProperty("id").GetInt32().Should().Be(orderId);
    }

    [Fact]
    public async Task GetOrderById_NonExistent_Returns404()
    {
        var token = await _client.GetTokenAsync("admin@test.com", "Admin123!");
        _client.SetBearerToken(token);

        var response = await _client.GetAsync("/api/orders/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateStatus_AsAdmin_Returns200()
    {
        var adminToken = await _client.GetTokenAsync("admin@test.com", "Admin123!");
        _client.SetBearerToken(adminToken);

        var userToken = await _client.GetTokenAsync("user@test.com", "User1234!");
        using var userClient = _factory.CreateClient();
        userClient.SetBearerToken(userToken);

        var carId      = await GetAvailableCarIdAsync();
        var createResp = await userClient.PostAsJsonAsync("/api/orders", new { carId });
        var created    = await createResp.ReadAsAsync<JsonElement>();
        var orderId    = created.GetProperty("id").GetInt32();

        _client.SetBearerToken(adminToken);
        var response = await _client.PatchAsJsonAsync(
            $"/api/orders/{orderId}/status", new { status = 1 });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var order = await response.ReadAsAsync<JsonElement>();
        order.GetProperty("status").GetString().Should().Be("Confirmed");
    }

    [Fact]
    public async Task CancelOrder_ByOwner_Returns200()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        var carId      = await GetAvailableCarIdAsync();
        var createResp = await _client.PostAsJsonAsync("/api/orders", new { carId });
        var created    = await createResp.ReadAsAsync<JsonElement>();
        var orderId    = created.GetProperty("id").GetInt32();

        var response = await _client.PostAsync($"/api/orders/{orderId}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var order = await response.ReadAsAsync<JsonElement>();
        order.GetProperty("status").GetString().Should().Be("Cancelled");
    }

    [Fact]
    public async Task CreateOrder_Anonymous_Returns401()
    {
        using var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/orders", new { carId = 1 });
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
