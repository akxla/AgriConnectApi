using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Scalar.AspNetCore;

using AgriConnectApi.Data;
using AgriConnectApi.IServices;
using AgriConnectApi.Services;
using AgriConnectApi.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "Database connection string not found.")));

var officerServiceUrl = builder.Configuration["OfficerService:BaseUrl"];
if (!string.IsNullOrWhiteSpace(officerServiceUrl) &&
    Uri.TryCreate(officerServiceUrl, UriKind.Absolute, out var officerUri) &&
    (officerUri.Scheme == Uri.UriSchemeHttp || officerUri.Scheme == Uri.UriSchemeHttps))
{
    builder.Services.AddHttpClient("OfficerService", client =>
    {
        client.BaseAddress = officerUri;
        client.Timeout = TimeSpan.FromSeconds(15);
    });
}

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(FileOptions =>
{
    FileOptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization();

// Dependency Injection
//code
builder.Services.AddScoped<IAuthService, AuthService>();

// Farmer Services
builder.Services.AddScoped<IPasswordHasher<Farmer>, PasswordHasher<Farmer>>();
builder.Services.AddScoped<IFarmerService, FarmerProfileService>();
builder.Services.AddScoped<ISupplyRequestService, SupplyRequestService>();
builder.Services.AddScoped<ICropListingService, CropListingService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Supplier Services
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<ISupplierRegionScopeService, SupplierRegionScopeService>();
builder.Services.AddScoped<ICropMarketplaceService, CropMarketplaceService>();
builder.Services.AddScoped<ISupplierOrderService, SupplierOrderService>();
builder.Services.AddScoped<IQuotationService, QuotationService>();
builder.Services.AddScoped<ISupplierDashboardService, SupplierDashboardService>();

// Officer & Admin
builder.Services.AddScoped<
    IOfficerDashboardService,
    OfficerDashboardService>();

builder.Services.AddScoped<
    IQuotationVerificationService,
    QuotationVerificationService>();

builder.Services.AddScoped<
    ISupplyRequestReviewService,
    SupplyRequestReviewService>();

builder.Services.AddScoped<
    IAdminOfficerDirectoryService,
    AdminOfficerDirectoryService>();

builder.Services.AddScoped<
    IAdminOfficerManagementService,
    AdminOfficerManagementService>();

builder.Services.AddScoped<
    IAdminDashboardService,
    AdminDashboardService>();

builder.Services.AddScoped<
    IOfficerProfileService,
    OfficerProfileService>();

builder.Services.AddScoped<
    IRecommendationService,
    RecommendationService>();


// CORS for cross-origin requests
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Map service exceptions to proper HTTP status codes
app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var (status, title) = error switch
        {
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Bad Request"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (StatusCodes.Status500InternalServerError, "Server Error")
        };

        await Results.Problem(
            title: title,
            detail: error?.Message,
            statusCode: status
        ).ExecuteAsync(context);
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors("AllowAll");

// For frontend
app.UseDefaultFiles(); // Automatically serves wwwroot/index.html at "/"
app.UseStaticFiles();  // Serves files inside wwwroot/

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Service = "AgriConnectApi",
        Timestamp = DateTime.UtcNow
    });
});

app.MapGet("/health/database", async (
    AppDbContext db,
    CancellationToken ct) =>
{
    try
    {
        bool connected = await db.Database.CanConnectAsync(ct);

        return Results.Ok(new
        {
            Status = connected ? "Connected" : "Disconnected",
            Database = "AgriConnectDb"
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Database connection failed",
            detail: ex.Message);
    }
});

app.Run();
