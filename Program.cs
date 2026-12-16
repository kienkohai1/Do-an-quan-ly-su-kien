using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;
using quản_lý_sự_kiện.Models.Entities;
using quản_lý_sự_kiện.Services;
using quản_lý_sự_kiện.Workers;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. SQL Server / EF Core
var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(defaultConnection));

// 2. Redis Singleton (StackExchange.Redis)
var redisConnection = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var config = ConfigurationOptions.Parse(redisConnection);
    config.AbortOnConnectFail = false;
    return ConnectionMultiplexer.Connect(config);
});

// 3. Cookie Authentication & RBAC (Phase 2)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "EventTicketingAI.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;

        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async context =>
            {
                var userId = context.Principal.GetUserId();
                if (!userId.HasValue)
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var dbUser = await db.Users
                    .AsNoTracking()
                    .Where(u => u.Id == userId.Value)
                    .Select(u => new { u.Id, u.FullName, u.Email, u.Role, u.IsActive })
                    .FirstOrDefaultAsync();

                if (dbUser == null || !dbUser.IsActive)
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    return;
                }

                // Tự động làm mới Claims nếu Admin vừa đổi vai trò hoặc đổi tên tài khoản
                var currentRole = context.Principal.GetUserRole();
                var currentName = context.Principal.GetDisplayName();
                if (!string.Equals(currentRole, dbUser.Role, StringComparison.Ordinal) ||
                    !string.Equals(currentName, dbUser.FullName, StringComparison.Ordinal))
                {
                    var refreshedClaims = new List<Claim>
                    {
                        new(ClaimTypes.NameIdentifier, dbUser.Id.ToString()),
                        new(ClaimTypes.Name, dbUser.FullName),
                        new(ClaimTypes.Email, dbUser.Email),
                        new(ClaimTypes.Role, dbUser.Role)
                    };
                    var identity = new ClaimsIdentity(refreshedClaims, CookieAuthenticationDefaults.AuthenticationScheme);
                    context.ReplacePrincipal(new ClaimsPrincipal(identity));
                    context.ShouldRenew = true;
                }
            }
        };
    });

builder.Services.AddAuthorization();

// 4. Application Services
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IImageUploadService, ImageUploadService>();
builder.Services.AddHttpClient<IAiSyncService, HttpAiSyncService>((sp, client) =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var baseUrl = cfg["InternalApi:AiServiceBaseUrl"] ?? "http://localhost:8000";
    var apiKey = cfg["InternalApi:ApiKey"] ?? string.Empty;
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(30);
    if (!string.IsNullOrWhiteSpace(apiKey))
    {
        client.DefaultRequestHeaders.Add("X-Internal-Api-Key", apiKey);
    }
});

// 5. Phase 3 Booking, Lock, Payment, QR & Cleanup Worker
builder.Services.AddSingleton<IRedisLockService, RedisLockService>();
builder.Services.AddSingleton<IQrTicketService, QrTicketService>();
builder.Services.AddSingleton<IPaymentService, PaymentService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddHostedService<ExpiredOrderCleanupWorker>();

// 6. Phase 5 ChatProxy & Rate Limiter
builder.Services.AddSingleton<IChatRateLimiter, ChatRateLimiter>();
builder.Services.AddHttpClient("AiChatClient", (sp, client) =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var baseUrl = cfg["InternalApi:AiServiceBaseUrl"] ?? "http://localhost:8000";
    var apiKey = cfg["InternalApi:ApiKey"] ?? string.Empty;
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(45);
    if (!string.IsNullOrWhiteSpace(apiKey))
    {
        client.DefaultRequestHeaders.Add("X-Internal-Api-Key", apiKey);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Không ép redirect HTTPS cho internal API và healthcheck (tránh lỗi 307 khi ai-service gọi qua http://localhost:5228)
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/internal") &&
               !context.Request.Path.StartsWithSegments("/health"),
    branch => branch.UseHttpsRedirection());
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Healthcheck endpoint (SPEC 8.1 / 8.2)
app.MapGet("/health", async (AppDbContext db, IConnectionMultiplexer redis) =>
{
    var sqlOk = false;
    try
    {
        sqlOk = await db.Database.CanConnectAsync();
    }
    catch
    {
        sqlOk = false;
    }

    var redisOk = false;
    try
    {
        if (redis.IsConnected)
        {
            await redis.GetDatabase().PingAsync();
            redisOk = true;
        }
    }
    catch
    {
        redisOk = false;
    }

    var status = sqlOk && redisOk ? "healthy" : "degraded";
    var payload = new
    {
        status,
        service = "EventWeb",
        dependencies = new
        {
            sqlServer = sqlOk ? "up" : "down",
            redis = redisOk ? "up" : "down"
        },
        timestampUtc = DateTime.UtcNow
    };

    return sqlOk && redisOk
        ? Results.Ok(payload)
        : Results.Json(payload, statusCode: StatusCodes.Status503ServiceUnavailable);
});

app.MapControllerRoute(
    name: "event-detail",
    pattern: "Event/Detail/{slug}",
    defaults: new { controller = "Event", action = "Detail" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Migrate & Seed dữ liệu mẫu trong môi trường Development
if (app.Environment.IsDevelopment())
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var pending = await db.Database.GetPendingMigrationsAsync();
        if (pending.Any())
        {
            await db.Database.MigrateAsync();
        }

        await DbInitializer.SeedAsync(app.Services);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(
            ex,
            "Chưa thể tự động migrate/seed CSDL. Hãy kiểm tra SQL Server và chạy 'dotnet ef migrations add InitialCreate' + 'dotnet ef database update'.");
    }
}

app.Run();
