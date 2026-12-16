using AgriConnectApi.Data;
using AgriConnectApi.DTOs.AdminDashboard;
using AgriConnectApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AdminDashboardService> _logger;

        public AdminDashboardService(
            AppDbContext context,
            ILogger<AdminDashboardService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<AdminDashboardDto> GetDashboardAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalFarmers = await _context.Users
                .CountAsync(u => u.Role == "Farmer");
            var totalAgriculturalSupplies = await _context.Products.CountAsync();

            var totalSuppliers = await _context.Users
                .CountAsync(u => u.Role == "Supplier");
            var totalOfficerUsers = await _context.Users
                .CountAsync(u => u.Role == "Agricultural_Officer");

            var totalOfficers = await _context.AgricultureOfficers.CountAsync();

            var activeOfficers = await _context.AgricultureOfficers
                .CountAsync(o => o.IsActive);

            var totalRecommendations = await _context.Recommendations
                .CountAsync();

            var publishedRecommendations = await _context.Recommendations
                .CountAsync(r => r.Status == "Published");

            var draftRecommendations = await _context.Recommendations
                .CountAsync(r => r.Status == "Draft");

            var archivedRecommendations = await _context.Recommendations
                .CountAsync(r => r.Status == "Archived");

            var dashboard = new AdminDashboardDto
            {
                TotalUsers = totalUsers,
                TotalFarmers = totalFarmers,
                TotalSuppliers = totalSuppliers,
                TotalAgriculturalSupplies = totalAgriculturalSupplies,
                TotalOfficerUsers = totalOfficerUsers,

                TotalOfficers = totalOfficers,
                ActiveOfficers = activeOfficers,
                InactiveOfficers = totalOfficers - activeOfficers,

                TotalRecommendations = totalRecommendations,
                PublishedRecommendations = publishedRecommendations,
                DraftRecommendations = draftRecommendations,
                ArchivedRecommendations = archivedRecommendations,

                GeneratedAtUtc = DateTime.UtcNow
            };

            _logger.LogInformation(
                "Admin dashboard statistics retrieved successfully.");

            return dashboard;
        }
    }
}
