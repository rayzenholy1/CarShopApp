using System.Text;
using CarShopApp.Data;
using CarShopApp.Middleware;
using CarShopApp.Models;
using CarShopApp.Repositories;
using CarShopApp.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));

builder.Services.AddIdentity<AppUser, IdentityRole>(o =>
{
    o.Password.RequireDigit           = true;
    o.Password.RequireLowercase       = true;
    o.Password.RequireUppercase       = true;
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequiredLength         = 8;
    o.User.RequireUniqueEmail         = true;
    o.Lockout.MaxFailedAccessAttempts = 5;
    o.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

var jwtSection = builder.Configuration.GetSection("JwtSettings");
var jwtSettings = new JwtSettings
{
    Secret             = jwtSection["Secret"]!,
    Issuer             = jwtSection["Issuer"]!,
    Audience           = jwtSection["Audience"]!,
    AccessTokenMinutes = int.Parse(jwtSection["AccessTokenMinutes"]!),
    RefreshTokenDays   = int.Parse(jwtSection["RefreshTokenDays"]!)
};
builder.Services.AddSingleton(jwtSettings);

builder.Services.AddAuthentication(o =>
{
    o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    o.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
        ValidateIssuer   = true, ValidIssuer   = jwtSettings.Issuer,
        ValidateAudience = true, ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true, ClockSkew     = TimeSpan.Zero
    };
    o.Events = new JwtBearerEvents
    {
        OnChallenge = ctx =>
        {
            ctx.HandleResponse();
            ctx.Response.StatusCode  = 401;
            ctx.Response.ContentType = "application/problem+json";
            return ctx.Response.WriteAsync(
                System.Text.Json.JsonSerializer.Serialize(new
                {
                    type = "https://httpstatuses.com/401", title = "Unauthorized",
                    status = 401, detail = "Access token is missing or invalid.",
                    instance = ctx.Request.Path.Value
                }));
        },
        OnForbidden = ctx =>
        {
            ctx.Response.StatusCode  = 403;
            ctx.Response.ContentType = "application/problem+json";
            return ctx.Response.WriteAsync(
                System.Text.Json.JsonSerializer.Serialize(new
                {
                    type = "https://httpstatuses.com/403", title = "Forbidden",
                    status = 403, detail = "You do not have permission.",
                    instance = ctx.Request.Path.Value
                }));
        }
    };
});

builder.Services.AddAuthorization();

builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<ICarRepository,          CarRepository>();
builder.Services.AddScoped<IOrderRepository,        OrderRepository>();
builder.Services.AddScoped<IJwtService,             JwtService>();
builder.Services.AddScoped<IAuthService,            AuthService>();
builder.Services.AddScoped<ICarService,             CarService>();
builder.Services.AddScoped<IOrderService,           OrderService>();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(o =>
    {
        o.InvalidModelStateResponseFactory = ctx =>
        {
            var traceId = System.Diagnostics.Activity.Current?.Id
                       ?? ctx.HttpContext.TraceIdentifier;
            var problem = new ValidationProblemDetails(ctx.ModelState)
            {
                Type     = "https://httpstatuses.com/400",
                Title    = "Validation Failed",
                Status   = 400,
                Instance = ctx.HttpContext.Request.Path
            };
            problem.Extensions["traceId"] = traceId;
            return new BadRequestObjectResult(problem)
                { ContentTypes = { "application/problem+json" } };
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "CarShop API",
        Version     = "v1",
        Description = "Car Shop with JWT Authentication & Authorization"
    });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization", Type = SecuritySchemeType.Http,
        Scheme = "Bearer", BearerFormat = "JWT", In = ParameterLocation.Header,
        Description = "Enter: Bearer {access_token}"
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                    { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/swagger/v1/swagger.json", "CarShop API v1");
        o.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
