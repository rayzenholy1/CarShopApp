using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CarShopApp.Models;

namespace CarShopApp.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Car>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Price).HasColumnType("decimal(18,2)");
            e.Property(c => c.Status).HasConversion<int>();
        });

        builder.Entity<Order>(e =>
        {
            e.HasKey(o => o.Id);
            e.Property(o => o.TotalPrice).HasColumnType("decimal(18,2)");
            e.Property(o => o.Status).HasConversion<int>();
            e.HasOne(o => o.AppUser)
             .WithMany(u => u.Orders)
             .HasForeignKey(o => o.AppUserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Car)
             .WithMany(c => c.Orders)
             .HasForeignKey(o => o.CarId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RefreshToken>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Token).IsRequired().HasMaxLength(500);
            e.HasOne(t => t.AppUser)
             .WithMany(u => u.RefreshTokens)
             .HasForeignKey(t => t.AppUserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(t => t.Token).IsUnique();
        });
    }
}
