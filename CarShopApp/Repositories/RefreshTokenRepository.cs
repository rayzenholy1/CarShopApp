using Microsoft.EntityFrameworkCore;
using CarShopApp.Data;
using CarShopApp.Models;

namespace CarShopApp.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> FindByTokenAsync(string token);
    Task AddAsync(RefreshToken token);
    Task RevokeAsync(RefreshToken token);
    Task RevokeAllForUserAsync(string userId);
}

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _ctx;

    public RefreshTokenRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<RefreshToken?> FindByTokenAsync(string token)
        => _ctx.RefreshTokens.Include(t => t.AppUser)
               .FirstOrDefaultAsync(t => t.Token == token);

    public async Task AddAsync(RefreshToken token)
    {
        await _ctx.RefreshTokens.AddAsync(token);
        await _ctx.SaveChangesAsync();
    }

    public async Task RevokeAsync(RefreshToken token)
    {
        token.IsRevoked = true;
        await _ctx.SaveChangesAsync();
    }

    public async Task RevokeAllForUserAsync(string userId)
    {
        var tokens = await _ctx.RefreshTokens
            .Where(t => t.AppUserId == userId && !t.IsRevoked).ToListAsync();
        tokens.ForEach(t => t.IsRevoked = true);
        await _ctx.SaveChangesAsync();
    }
}
