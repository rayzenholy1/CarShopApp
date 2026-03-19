using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using CarShopApp.Data;

#nullable disable

namespace CarShopApp.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder b)
    {
#pragma warning disable 612, 618
        b.HasAnnotation("ProductVersion", "8.0.0")
         .HasAnnotation("Relational:MaxIdentifierLength", 128);
        Microsoft.EntityFrameworkCore.SqlServerModelBuilderExtensions.UseIdentityColumns(b);

        b.Entity("CarShopApp.Models.AppUser", e =>
        {
            e.Property<string>("Id").HasColumnType("nvarchar(450)");
            e.Property<int>("AccessFailedCount").HasColumnType("int");
            e.Property<string>("ConcurrencyStamp").HasColumnType("nvarchar(max)");
            e.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            e.Property<string>("Email").HasMaxLength(256).HasColumnType("nvarchar(256)");
            e.Property<bool>("EmailConfirmed").HasColumnType("bit");
            e.Property<string>("FirstName").HasMaxLength(100).HasColumnType("nvarchar(100)");
            e.Property<string>("LastName").HasMaxLength(100).HasColumnType("nvarchar(100)");
            e.Property<int>("Age").HasColumnType("int");
            e.Property<bool>("IsActive").HasColumnType("bit");
            e.Property<DateTime?>("LastLoginAt").HasColumnType("datetime2");
            e.Property<bool>("LockoutEnabled").HasColumnType("bit");
            e.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("datetimeoffset");
            e.Property<string>("NormalizedEmail").HasMaxLength(256).HasColumnType("nvarchar(256)");
            e.Property<string>("NormalizedUserName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            e.Property<string>("PasswordHash").HasColumnType("nvarchar(max)");
            e.Property<string>("PhoneNumber").HasColumnType("nvarchar(max)");
            e.Property<bool>("PhoneNumberConfirmed").HasColumnType("bit");
            e.Property<string>("SecurityStamp").HasColumnType("nvarchar(max)");
            e.Property<bool>("TwoFactorEnabled").HasColumnType("bit");
            e.Property<string>("UserName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            e.HasKey("Id");
            e.HasIndex("NormalizedEmail").HasDatabaseName("EmailIndex");
            e.HasIndex("NormalizedUserName").IsUnique().HasDatabaseName("UserNameIndex")
             .HasFilter("[NormalizedUserName] IS NOT NULL");
            e.ToTable("AspNetUsers");
        });

        b.Entity("CarShopApp.Models.Car", e =>
        {
            e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            Microsoft.EntityFrameworkCore.SqlServerPropertyBuilderExtensions.UseIdentityColumn(e.Property<int>("Id"));
            e.Property<string>("Brand").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            e.Property<string>("Model").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            e.Property<int>("Year").HasColumnType("int");
            e.Property<decimal>("Price").HasColumnType("decimal(18,2)");
            e.Property<string>("Color").HasMaxLength(50).HasColumnType("nvarchar(50)");
            e.Property<int>("Mileage").HasColumnType("int");
            e.Property<string>("FuelType").HasMaxLength(100).HasColumnType("nvarchar(100)");
            e.Property<string>("Transmission").HasMaxLength(100).HasColumnType("nvarchar(100)");
            e.Property<string>("Description").HasMaxLength(2000).HasColumnType("nvarchar(2000)");
            e.Property<int>("Status").HasColumnType("int");
            e.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            e.Property<DateTime?>("UpdatedAt").HasColumnType("datetime2");
            e.HasKey("Id");
            e.ToTable("Cars");
        });

        b.Entity("CarShopApp.Models.Order", e =>
        {
            e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            Microsoft.EntityFrameworkCore.SqlServerPropertyBuilderExtensions.UseIdentityColumn(e.Property<int>("Id"));
            e.Property<string>("AppUserId").IsRequired().HasColumnType("nvarchar(450)");
            e.Property<int>("CarId").HasColumnType("int");
            e.Property<decimal>("TotalPrice").HasColumnType("decimal(18,2)");
            e.Property<int>("Status").HasColumnType("int");
            e.Property<string>("Notes").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            e.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            e.Property<DateTime?>("UpdatedAt").HasColumnType("datetime2");
            e.HasKey("Id");
            e.HasIndex("AppUserId");
            e.HasIndex("CarId");
            e.ToTable("Orders");
        });

        b.Entity("CarShopApp.Models.RefreshToken", e =>
        {
            e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            Microsoft.EntityFrameworkCore.SqlServerPropertyBuilderExtensions.UseIdentityColumn(e.Property<int>("Id"));
            e.Property<string>("AppUserId").IsRequired().HasColumnType("nvarchar(450)");
            e.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            e.Property<DateTime>("ExpiresAt").HasColumnType("datetime2");
            e.Property<bool>("IsRevoked").HasColumnType("bit");
            e.Property<string>("ReplacedByToken").HasMaxLength(500).HasColumnType("nvarchar(500)");
            e.Property<string>("Token").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            e.HasKey("Id");
            e.HasIndex("Token").IsUnique();
            e.HasIndex("AppUserId");
            e.ToTable("RefreshTokens");
        });

        b.Entity("CarShopApp.Models.Order", e =>
        {
            e.HasOne("CarShopApp.Models.AppUser", "AppUser")
             .WithMany("Orders").HasForeignKey("AppUserId")
             .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict).IsRequired();
            e.HasOne("CarShopApp.Models.Car", "Car")
             .WithMany("Orders").HasForeignKey("CarId")
             .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict).IsRequired();
            e.Navigation("AppUser"); e.Navigation("Car");
        });

        b.Entity("CarShopApp.Models.RefreshToken", e =>
        {
            e.HasOne("CarShopApp.Models.AppUser", "AppUser")
             .WithMany("RefreshTokens").HasForeignKey("AppUserId")
             .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Cascade).IsRequired();
            e.Navigation("AppUser");
        });

        b.Entity("CarShopApp.Models.AppUser", e =>
        {
            e.Navigation("Orders"); e.Navigation("RefreshTokens");
        });

        b.Entity("CarShopApp.Models.Car", e => { e.Navigation("Orders"); });
#pragma warning restore 612, 618
    }
}
