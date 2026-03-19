using System.Security.Claims;
using CarShopApp.Models;
using CarShopApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarShopApp.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    [ProducesResponseType(typeof(UserResponseDto), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);
        return CreatedAtAction(nameof(Register), new { id = result.Id }, result);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
        => Ok(await _auth.LoginAsync(dto));

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        => Ok(await _auth.RefreshAsync(dto.RefreshToken));

    [HttpPost("revoke")]
    [Authorize]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Revoke([FromBody] RefreshTokenDto dto)
    {
        await _auth.RevokeAsync(dto.RefreshToken);
        return NoContent();
    }

    [HttpPost("revoke-all")]
    [Authorize]
    [ProducesResponseType(204)]
    public async Task<IActionResult> RevokeAll()
    {
        await _auth.RevokeAllAsync(CurrentUserId());
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(object), 200)]
    public IActionResult Me() => Ok(new
    {
        userId   = CurrentUserId(),
        email    = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email"),
        userName = User.FindFirstValue(ClaimTypes.Name)  ?? User.FindFirstValue("unique_name"),
        roles    = User.FindAll(ClaimTypes.Role).Select(c => c.Value)
    });

    private string CurrentUserId()
        => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new CarShopApp.Exceptions.UnauthorizedAppException("Cannot resolve user.");
}
