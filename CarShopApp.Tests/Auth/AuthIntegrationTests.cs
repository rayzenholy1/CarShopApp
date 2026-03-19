using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace CarShopApp.Tests.Auth;

public class AuthIntegrationTests : IClassFixture<CarShopWebFactory>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(CarShopWebFactory factory)
        => _client = factory.CreateClient();

    [Fact]
    public async Task Register_ValidData_Returns201WithUserDto()
    {
        var dto = new
        {
            email           = $"newuser_{Guid.NewGuid():N}@test.com",
            userName        = $"user_{Guid.NewGuid().ToString("N")[..8]}",
            password        = "Test1234!",
            confirmPassword = "Test1234!",
            age             = 25
        };

        var response = await _client.PostAsJsonAsync("/api/auth/register", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.ReadAsAsync<JsonElement>();
        body.GetProperty("email").GetString().Should().Be(dto.email);
        body.GetProperty("userName").GetString().Should().Be(dto.userName);
        body.GetProperty("roles").EnumerateArray()
            .Select(r => r.GetString()).Should().Contain("User");
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409()
    {
        var dto = new
        {
            email           = "user@test.com",
            userName        = "someuniquename",
            password        = "Test1234!",
            confirmPassword = "Test1234!",
            age             = 25
        };

        var response = await _client.PostAsJsonAsync("/api/auth/register", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_PasswordMismatch_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "x@test.com", userName = "xyz123",
            password = "Test1234!", confirmPassword = "Different!",
            age = 25
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("ConfirmPassword");
    }

    [Fact]
    public async Task Register_ShortPassword_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "x2@test.com", userName = "xyz456",
            password = "short", confirmPassword = "short",
            age = 25
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_ValidCredentials_Returns200WithTokens()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { email = "user@test.com", password = "User1234!" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.ReadAsAsync<JsonElement>();
        body.GetProperty("accessToken").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("refreshToken").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("user").GetProperty("email").GetString()
            .Should().Be("user@test.com");
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { email = "user@test.com", password = "WrongPassword!" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_NonExistentEmail_Returns401()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { email = "nobody@nowhere.com", password = "Pass1234!" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Refresh_ValidToken_Returns200WithNewTokens()
    {
        var loginResp = await _client.PostAsJsonAsync("/api/auth/login",
            new { email = "user@test.com", password = "User1234!" });
        var loginBody  = await loginResp.ReadAsAsync<JsonElement>();
        var refreshToken = loginBody.GetProperty("refreshToken").GetString()!;

        var response = await _client.PostAsJsonAsync("/api/auth/refresh",
            new { refreshToken });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.ReadAsAsync<JsonElement>();
        body.GetProperty("accessToken").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("refreshToken").GetString().Should().NotBe(refreshToken);
    }

    [Fact]
    public async Task Refresh_InvalidToken_Returns401()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/refresh",
            new { refreshToken = "totally-invalid-token" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_WithValidToken_ReturnsClaims()
    {
        var token = await _client.GetTokenAsync("user@test.com", "User1234!");
        _client.SetBearerToken(token);

        var response = await _client.GetAsync("/api/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.ReadAsAsync<JsonElement>();
        body.GetProperty("email").GetString().Should().Be("user@test.com");
    }

    [Fact]
    public async Task Me_WithoutToken_Returns401()
    {
        using var client = new CarShopWebFactory().CreateClient();
        var response = await client.GetAsync("/api/auth/me");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task RevokeAll_WithValidToken_Returns204()
    {
        var token = await _client.GetTokenAsync("manager@test.com", "Mngr1234!");
        _client.SetBearerToken(token);

        var response = await _client.PostAsync("/api/auth/revoke-all", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
