using Microsoft.EntityFrameworkCore;
using AgriConnectApi.Data;
using AgriConnectApi.IServices;
using AgriConnectApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "Database connection string not found.")));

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


var app = builder.Build();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();