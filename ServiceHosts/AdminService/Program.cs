
using System.Text;
using AgriConnectApi.Data;
using AgriConnectApi.IServices;
using AgriConnectApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

var adminConnection = builder.Configuration
    .GetConnectionString("AdminConnection");

if (string.IsNullOrWhiteSpace(adminConnection))
{
    throw new InvalidOperationException(
        "Admin database connection string is missing.");
}

builder.Services.AddDbContext<AdminDbContext>(options =>
    options.UseSqlServer(adminConnection));

builder.Services.AddScoped<
    IAdminOfficerDirectoryService,
    AdminOfficerDirectoryService>();

builder.Services.AddScoped<
    IAdminOfficerManagementService,
    AdminOfficerManagementService>();

builder.Services.AddScoped<
    IAdminDashboardService,
    AdminDashboardService>();

var officerServiceUrl =
    builder.Configuration["OfficerService:BaseUrl"];

if (string.IsNullOrWhiteSpace(officerServiceUrl) ||
    !Uri.TryCreate(
        officerServiceUrl,
        UriKind.Absolute,
        out var officerUri) ||
    (officerUri.Scheme != Uri.UriSchemeHttp &&
     officerUri.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException(
        "Valid Officer Service URL is required.");
}

builder.Services.AddHttpClient("OfficerService", client =>
{
    client.BaseAddress = officerUri;
    client.Timeout = TimeSpan.FromSeconds(15);
});

var jwtSecret =
    builder.Configuration["JwtSettings:SecretKey"];

var jwtIssuer =
    builder.Configuration["JwtSettings:Issuer"];

var jwtAudience =
    builder.Configuration["JwtSettings:Audience"];

if (string.IsNullOrWhiteSpace(jwtSecret) ||
    Encoding.UTF8.GetByteCount(jwtSecret) < 32)
{
    throw new InvalidOperationException(
        "A JWT secret of at least 32 bytes must be configured.");
}

if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT issuer and audience must be configured.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSecret)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new
{
    service = "AdminService",
    status = "Running"
}));

// Lightweight health check for service availability.
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Service = "AdminService"
}))
.AllowAnonymous();

app.Run();
