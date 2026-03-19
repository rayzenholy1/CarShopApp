using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShopApp.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder m)
    {
        m.CreateTable("AspNetRoles", t => new
        {
            Id             = t.Column<string>("nvarchar(450)"),
            Name           = t.Column<string>("nvarchar(256)", maxLength: 256, nullable: true),
            NormalizedName = t.Column<string>("nvarchar(256)", maxLength: 256, nullable: true),
            ConcurrencyStamp = t.Column<string>("nvarchar(max)", nullable: true)
        }, c => c.PrimaryKey("PK_AspNetRoles", x => x.Id));

        m.CreateTable("AspNetUsers", t => new
        {
            Id                   = t.Column<string>("nvarchar(450)"),
            FirstName            = t.Column<string>("nvarchar(100)", maxLength: 100, nullable: true),
            LastName             = t.Column<string>("nvarchar(100)", maxLength: 100, nullable: true),
            Age                  = t.Column<int>("int"),
            IsActive             = t.Column<bool>("bit"),
            CreatedAt            = t.Column<DateTime>("datetime2"),
            LastLoginAt          = t.Column<DateTime>("datetime2", nullable: true),
            UserName             = t.Column<string>("nvarchar(256)", maxLength: 256, nullable: true),
            NormalizedUserName   = t.Column<string>("nvarchar(256)", maxLength: 256, nullable: true),
            Email                = t.Column<string>("nvarchar(256)", maxLength: 256, nullable: true),
            NormalizedEmail      = t.Column<string>("nvarchar(256)", maxLength: 256, nullable: true),
            EmailConfirmed       = t.Column<bool>("bit"),
            PasswordHash         = t.Column<string>("nvarchar(max)", nullable: true),
            SecurityStamp        = t.Column<string>("nvarchar(max)", nullable: true),
            ConcurrencyStamp     = t.Column<string>("nvarchar(max)", nullable: true),
            PhoneNumber          = t.Column<string>("nvarchar(max)", nullable: true),
            PhoneNumberConfirmed = t.Column<bool>("bit"),
            TwoFactorEnabled     = t.Column<bool>("bit"),
            LockoutEnd           = t.Column<DateTimeOffset>("datetimeoffset", nullable: true),
            LockoutEnabled       = t.Column<bool>("bit"),
            AccessFailedCount    = t.Column<int>("int")
        }, c => c.PrimaryKey("PK_AspNetUsers", x => x.Id));

        m.CreateTable("Cars", t => new
        {
            Id           = t.Column<int>("int").Annotation("SqlServer:Identity", "1, 1"),
            Brand        = t.Column<string>("nvarchar(100)", maxLength: 100),
            Model        = t.Column<string>("nvarchar(100)", maxLength: 100),
            Year         = t.Column<int>("int"),
            Price        = t.Column<decimal>("decimal(18,2)"),
            Color        = t.Column<string>("nvarchar(50)", maxLength: 50, nullable: true),
            Mileage      = t.Column<int>("int"),
            FuelType     = t.Column<string>("nvarchar(100)", maxLength: 100, nullable: true),
            Transmission = t.Column<string>("nvarchar(100)", maxLength: 100, nullable: true),
            Description  = t.Column<string>("nvarchar(2000)", maxLength: 2000, nullable: true),
            Status       = t.Column<int>("int"),
            CreatedAt    = t.Column<DateTime>("datetime2"),
            UpdatedAt    = t.Column<DateTime>("datetime2", nullable: true)
        }, c => c.PrimaryKey("PK_Cars", x => x.Id));

        m.CreateTable("AspNetRoleClaims", t => new
        {
            Id         = t.Column<int>("int").Annotation("SqlServer:Identity", "1, 1"),
            RoleId     = t.Column<string>("nvarchar(450)"),
            ClaimType  = t.Column<string>("nvarchar(max)", nullable: true),
            ClaimValue = t.Column<string>("nvarchar(max)", nullable: true)
        }, c =>
        {
            c.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
            c.ForeignKey("FK_AspNetRoleClaims_AspNetRoles_RoleId", x => x.RoleId, "AspNetRoles", "Id", onDelete: ReferentialAction.Cascade);
        });

        m.CreateTable("AspNetUserClaims", t => new
        {
            Id         = t.Column<int>("int").Annotation("SqlServer:Identity", "1, 1"),
            UserId     = t.Column<string>("nvarchar(450)"),
            ClaimType  = t.Column<string>("nvarchar(max)", nullable: true),
            ClaimValue = t.Column<string>("nvarchar(max)", nullable: true)
        }, c =>
        {
            c.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
            c.ForeignKey("FK_AspNetUserClaims_AspNetUsers_UserId", x => x.UserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
        });

        m.CreateTable("AspNetUserLogins", t => new
        {
            LoginProvider       = t.Column<string>("nvarchar(450)"),
            ProviderKey         = t.Column<string>("nvarchar(450)"),
            ProviderDisplayName = t.Column<string>("nvarchar(max)", nullable: true),
            UserId              = t.Column<string>("nvarchar(450)")
        }, c =>
        {
            c.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
            c.ForeignKey("FK_AspNetUserLogins_AspNetUsers_UserId", x => x.UserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
        });

        m.CreateTable("AspNetUserRoles", t => new
        {
            UserId = t.Column<string>("nvarchar(450)"),
            RoleId = t.Column<string>("nvarchar(450)")
        }, c =>
        {
            c.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
            c.ForeignKey("FK_AspNetUserRoles_AspNetRoles_RoleId", x => x.RoleId, "AspNetRoles", "Id", onDelete: ReferentialAction.Cascade);
            c.ForeignKey("FK_AspNetUserRoles_AspNetUsers_UserId", x => x.UserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
        });

        m.CreateTable("AspNetUserTokens", t => new
        {
            UserId        = t.Column<string>("nvarchar(450)"),
            LoginProvider = t.Column<string>("nvarchar(450)"),
            Name          = t.Column<string>("nvarchar(450)"),
            Value         = t.Column<string>("nvarchar(max)", nullable: true)
        }, c =>
        {
            c.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
            c.ForeignKey("FK_AspNetUserTokens_AspNetUsers_UserId", x => x.UserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
        });

        m.CreateTable("RefreshTokens", t => new
        {
            Id              = t.Column<int>("int").Annotation("SqlServer:Identity", "1, 1"),
            Token           = t.Column<string>("nvarchar(500)", maxLength: 500),
            ExpiresAt       = t.Column<DateTime>("datetime2"),
            IsRevoked       = t.Column<bool>("bit"),
            CreatedAt       = t.Column<DateTime>("datetime2"),
            ReplacedByToken = t.Column<string>("nvarchar(500)", maxLength: 500, nullable: true),
            AppUserId       = t.Column<string>("nvarchar(450)")
        }, c =>
        {
            c.PrimaryKey("PK_RefreshTokens", x => x.Id);
            c.ForeignKey("FK_RefreshTokens_AspNetUsers_AppUserId", x => x.AppUserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
        });

        m.CreateTable("Orders", t => new
        {
            Id         = t.Column<int>("int").Annotation("SqlServer:Identity", "1, 1"),
            AppUserId  = t.Column<string>("nvarchar(450)"),
            CarId      = t.Column<int>("int"),
            TotalPrice = t.Column<decimal>("decimal(18,2)"),
            Status     = t.Column<int>("int"),
            Notes      = t.Column<string>("nvarchar(1000)", maxLength: 1000, nullable: true),
            CreatedAt  = t.Column<DateTime>("datetime2"),
            UpdatedAt  = t.Column<DateTime>("datetime2", nullable: true)
        }, c =>
        {
            c.PrimaryKey("PK_Orders", x => x.Id);
            c.ForeignKey("FK_Orders_AspNetUsers_AppUserId", x => x.AppUserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Restrict);
            c.ForeignKey("FK_Orders_Cars_CarId", x => x.CarId, "Cars", "Id", onDelete: ReferentialAction.Restrict);
        });

        m.CreateIndex("IX_AspNetRoleClaims_RoleId",       "AspNetRoleClaims", "RoleId");
        m.CreateIndex("IX_AspNetUserClaims_UserId",        "AspNetUserClaims", "UserId");
        m.CreateIndex("IX_AspNetUserLogins_UserId",        "AspNetUserLogins", "UserId");
        m.CreateIndex("IX_AspNetUserRoles_RoleId",         "AspNetUserRoles",  "RoleId");
        m.CreateIndex("IX_Orders_AppUserId",               "Orders",           "AppUserId");
        m.CreateIndex("IX_Orders_CarId",                   "Orders",           "CarId");
        m.CreateIndex("IX_RefreshTokens_AppUserId",        "RefreshTokens",    "AppUserId");
        m.CreateIndex("IX_RefreshTokens_Token",            "RefreshTokens",    "Token", unique: true);
        m.CreateIndex("IX_AspNetRoles_NormalizedName",     "AspNetRoles",      "NormalizedName", unique: true, filter: "[NormalizedName] IS NOT NULL");
        m.CreateIndex("IX_AspNetUsers_NormalizedEmail",    "AspNetUsers",      "NormalizedEmail");
        m.CreateIndex("IX_AspNetUsers_NormalizedUserName", "AspNetUsers",      "NormalizedUserName", unique: true, filter: "[NormalizedUserName] IS NOT NULL");
    }

    protected override void Down(MigrationBuilder m)
    {
        m.DropTable("Orders");
        m.DropTable("RefreshTokens");
        m.DropTable("AspNetUserTokens");
        m.DropTable("AspNetUserRoles");
        m.DropTable("AspNetUserLogins");
        m.DropTable("AspNetUserClaims");
        m.DropTable("AspNetRoleClaims");
        m.DropTable("Cars");
        m.DropTable("AspNetUsers");
        m.DropTable("AspNetRoles");
    }
}
