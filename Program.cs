
using System.Text;
using AgriConnectApi.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);



var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string 'DefaultConnection' is missing.");
}

builder.Services.AddDbContext<FarmerDbContext>(options =>
    options.UseSqlServer(connectionString));




var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT Issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT Audience is missing.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ClockSkew = TimeSpan.Zero
        };
    });




builder.Services.AddAuthorization();



builder.Services.AddControllers();



builder.Services.AddOpenApi();




var app = builder.Build();




if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Scalar API documentation UI
    app.MapScalarApiReference();
}



app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();




app.MapControllers();



app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        Application = "AgriConnect Farmer Service",
        Status = "Running",
        Message = "Farmer Service API is working successfully."
    });
});

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Service = "FarmerService",
        Timestamp = DateTime.UtcNow
    });
});

app.MapGet("/health/database", async (
    FarmerDbContext db,
    CancellationToken ct) =>
{
    try
    {
        bool connected = await db.Database.CanConnectAsync(ct);

        return Results.Ok(new
        {
            Status = connected ? "Connected" : "Disconnected",
            Database = "AgriConnectFarmerDb"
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
