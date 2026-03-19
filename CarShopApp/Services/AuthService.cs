using Microsoft.AspNetCore.Identity;
using CarShopApp.Exceptions;
using CarShopApp.Models;
using CarShopApp.Repositories;

namespace CarShopApp.Services;

public interface IAuthService
{
    Task<UserResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RefreshAsync(string refreshToken);
    Task RevokeAsync(string refreshToken);
    Task RevokeAllAsync(string userId);
}

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _um;
    private readonly IRefreshTokenRepository _tokenRepo;
    private readonly IJwtService _jwt;
    private readonly JwtSettings _jwtSettings;

    public AuthService(UserManager<AppUser> um, IRefreshTokenRepository tokenRepo,
        IJwtService jwt, JwtSettings jwtSettings)
    {
        _um = um; _tokenRepo = tokenRepo; _jwt = jwt; _jwtSettings = jwtSettings;
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await _um.FindByEmailAsync(dto.Email) is not null)
            throw new ConflictException($"Email '{dto.Email}' is already registered.");

        if (await _um.FindByNameAsync(dto.UserName) is not null)
            throw new ConflictException($"Username '{dto.UserName}' is already taken.");

        var user = new AppUser
        {
            Email = dto.Email.ToLower(), UserName = dto.UserName,
            FirstName = dto.FirstName, LastName = dto.LastName,
            Age = dto.Age, IsActive = true, CreatedAt = DateTime.UtcNow
        };

        var result = await _um.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new ValidationAppException("Registration failed.",
                result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description }));

        await _um.AddToRoleAsync(user, "User");
        return await BuildUserDtoAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _um.FindByEmailAsync(dto.Email);
        if (user is null || !await _um.CheckPasswordAsync(user, dto.Password))
            throw new UnauthorizedAppException("Invalid email or password.");

        if (!user.IsActive)
            throw new ForbiddenException("Account is deactivated.");

        user.LastLoginAt = DateTime.UtcNow;
        await _um.UpdateAsync(user);

        return await IssueTokensAsync(user);
    }

    public async Task<AuthResponseDto> RefreshAsync(string refreshToken)
    {
        var stored = await _tokenRepo.FindByTokenAsync(refreshToken);
        if (stored is null || stored.IsRevoked)
        {
            if (stored is not null) await _tokenRepo.RevokeAllForUserAsync(stored.AppUserId);
            throw new UnauthorizedAppException("Refresh token is invalid.");
        }
        if (stored.ExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedAppException("Refresh token expired.");

        var user = stored.AppUser!;
        if (!user.IsActive) throw new ForbiddenException("Account is deactivated.");

        await _tokenRepo.RevokeAsync(stored);
        return await IssueTokensAsync(user);
    }

    public async Task RevokeAsync(string refreshToken)
    {
        var stored = await _tokenRepo.FindByTokenAsync(refreshToken)
            ?? throw new UnauthorizedAppException("Token not found.");
        await _tokenRepo.RevokeAsync(stored);
    }

    public Task RevokeAllAsync(string userId)
        => _tokenRepo.RevokeAllForUserAsync(userId);

    private async Task<AuthResponseDto> IssueTokensAsync(AppUser user)
    {
        var roles        = await _um.GetRolesAsync(user);
        var accessToken  = _jwt.GenerateAccessToken(user, roles);
        var rawRefresh   = _jwt.GenerateRefreshToken();

        await _tokenRepo.AddAsync(new RefreshToken
        {
            Token = rawRefresh, AppUserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays)
        });

        return new AuthResponseDto
        {
            AccessToken        = accessToken,
            RefreshToken       = rawRefresh,
            AccessTokenExpires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenMinutes),
            User               = await BuildUserDtoAsync(user)
        };
    }

    private async Task<UserResponseDto> BuildUserDtoAsync(AppUser user)
    {
        var roles = await _um.GetRolesAsync(user);
        return new UserResponseDto
        {
            Id = user.Id, Email = user.Email!, UserName = user.UserName!,
            FirstName = user.FirstName, LastName = user.LastName,
            Age = user.Age, IsActive = user.IsActive,
            Roles = roles, CreatedAt = user.CreatedAt, LastLoginAt = user.LastLoginAt
        };
    }
}
