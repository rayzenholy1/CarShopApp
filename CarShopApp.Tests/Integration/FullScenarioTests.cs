using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace CarShopApp.Tests.Integration;

public class FullScenarioTests : IClassFixture<CarShopWebFactory>
{
    private readonly CarShopWebFactory _factory;

    public FullScenarioTests(CarShopWebFactory factory) => _factory = factory;

    [Fact]
    public async Task FullFlow_RegisterLoginBrowseOrderCancel()
    {
        var client = _factory.CreateClient();

        var email    = $"buyer_{Guid.NewGuid():N}@test.com";
        var userName = $"buyer_{Guid.NewGuid().ToString("N")[..8]}";

        var regResp = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email, userName, password = "Buyer1234!", confirmPassword = "Buyer1234!", age = 28
        });
        regResp.StatusCode.Should().Be(HttpStatusCode.Created);

        var loginResp = await client.PostAsJsonAsync("/api/auth/login",
            new { email, password = "Buyer1234!" });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var loginBody    = await loginResp.ReadAsAsync<JsonElement>();
        var accessToken  = loginBody.GetProperty("accessToken").GetString()!;
        var refreshToken = loginBody.GetProperty("refreshToken").GetString()!;

        accessToken.Should().NotBeNullOrEmpty();
        client.SetBearerToken(accessToken);

        var carsResp = await client.GetAsync("/api/cars");
        carsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cars = await carsResp.ReadAsAsync<JsonElement[]>();
        cars.Should().NotBeEmpty();

        var available = cars!.FirstOrDefault(c =>
            c.GetProperty("status").GetString() == "Available");
        available.Should().NotBeNull();
        var carId = available!.Value.GetProperty("id").GetInt32();

        var orderResp = await client.PostAsJsonAsync("/api/orders",
            new { carId, notes = "Full flow test" });
        orderResp.StatusCode.Should().Be(HttpStatusCode.Created);

        var order   = await orderResp.ReadAsAsync<JsonElement>();
        var orderId = order.GetProperty("id").GetInt32();
        order.GetProperty("status").GetString().Should().Be("Pending");

        var myOrdersResp = await client.GetAsync("/api/orders/my");
        myOrdersResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var myOrders = await myOrdersResp.ReadAsAsync<JsonElement[]>();
        myOrders!.Should().Contain(o => o.GetProperty("id").GetInt32() == orderId);

        var carAfterResp = await client.GetAsync($"/api/cars/{carId}");
        var carAfter     = await carAfterResp.ReadAsAsync<JsonElement>();
        carAfter.GetProperty("status").GetString().Should().Be("Reserved");

        var cancelResp = await client.PostAsync($"/api/orders/{orderId}/cancel", null);
        cancelResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cancelled = await cancelResp.ReadAsAsync<JsonElement>();
        cancelled.GetProperty("status").GetString().Should().Be("Cancelled");

        var carRestoredResp = await client.GetAsync($"/api/cars/{carId}");
        var carRestored     = await carRestoredResp.ReadAsAsync<JsonElement>();
        carRestored.GetProperty("status").GetString().Should().Be("Available");

        var refreshResp = await client.PostAsJsonAsync("/api/auth/refresh",
            new { refreshToken });
        refreshResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var refreshBody = await refreshResp.ReadAsAsync<JsonElement>();
        refreshBody.GetProperty("accessToken").GetString().Should().NotBe(accessToken);

        var newToken = refreshBody.GetProperty("accessToken").GetString()!;
        client.SetBearerToken(newToken);

        var revokeResp = await client.PostAsync("/api/auth/revoke-all", null);
        revokeResp.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task AdminFlow_CreateCarConfirmOrderMarkSold()
    {
        var adminClient = _factory.CreateClient();
        var userClient  = _factory.CreateClient();

        var adminToken = await adminClient.GetTokenAsync("admin@test.com", "Admin123!");
        var userToken  = await userClient.GetTokenAsync("user@test.com",  "User1234!");

        adminClient.SetBearerToken(adminToken);
        userClient.SetBearerToken(userToken);

        var createCarResp = await adminClient.PostAsJsonAsync("/api/cars", new
        {
            brand = "Lamborghini", model = "Huracan", year = 2023,
            price = 250000, color = "Orange", mileage = 100,
            fuelType = "Gasoline", transmission = "Automatic"
        });
        createCarResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var newCar = await createCarResp.ReadAsAsync<JsonElement>();
        var carId  = newCar.GetProperty("id").GetInt32();

        var orderResp = await userClient.PostAsJsonAsync("/api/orders", new { carId });
        orderResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var order   = await orderResp.ReadAsAsync<JsonElement>();
        var orderId = order.GetProperty("id").GetInt32();

        var confirmResp = await adminClient.PatchAsJsonAsync(
            $"/api/orders/{orderId}/status", new { status = 1 });
        confirmResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var completeResp = await adminClient.PatchAsJsonAsync(
            $"/api/orders/{orderId}/status", new { status = 2 });
        completeResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var completedOrder = await completeResp.ReadAsAsync<JsonElement>();
        completedOrder.GetProperty("status").GetString().Should().Be("Completed");

        var soldCarResp = await adminClient.GetAsync($"/api/cars/{carId}");
        var soldCar     = await soldCarResp.ReadAsAsync<JsonElement>();
        soldCar.GetProperty("status").GetString().Should().Be("Sold");

        var deleteResp = await adminClient.DeleteAsync($"/api/cars/{carId}");
        deleteResp.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task RoleAccess_VerifyAllRoleBoundaries()
    {
        var anonClient    = _factory.CreateClient();
        var userClient    = _factory.CreateClient();
        var managerClient = _factory.CreateClient();
        var adminClient   = _factory.CreateClient();

        userClient.SetBearerToken(
            await userClient.GetTokenAsync("user@test.com", "User1234!"));
        managerClient.SetBearerToken(
            await managerClient.GetTokenAsync("manager@test.com", "Mngr1234!"));
        adminClient.SetBearerToken(
            await adminClient.GetTokenAsync("admin@test.com", "Admin123!"));

        (await anonClient.GetAsync("/api/cars")).StatusCode
            .Should().Be(HttpStatusCode.OK);

        (await anonClient.PostAsJsonAsync("/api/cars",
            new { brand = "X", model = "Y", year = 2020, price = 1000, mileage = 0 }))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        (await userClient.PostAsJsonAsync("/api/cars",
            new { brand = "X", model = "Y", year = 2020, price = 1000, mileage = 0 }))
            .StatusCode.Should().Be(HttpStatusCode.Forbidden);

        (await managerClient.PostAsJsonAsync("/api/cars",
            new { brand = "TestBrand", model = "TestModel", year = 2022, price = 20000, mileage = 0 }))
            .StatusCode.Should().Be(HttpStatusCode.Created);

        (await userClient.GetAsync("/api/orders"))
            .StatusCode.Should().Be(HttpStatusCode.Forbidden);

        (await adminClient.GetAsync("/api/orders"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await managerClient.GetAsync("/api/orders"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await userClient.GetAsync("/api/orders/my"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
