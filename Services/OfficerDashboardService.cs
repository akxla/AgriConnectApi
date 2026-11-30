
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using AgriConnectApi.Data;
using AgriConnectApi.DTOs.OfficerDashboard;
using AgriConnectApi.IServices;

using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services
{
    public class OfficerDashboardService
        : IOfficerDashboardService
    {
        private readonly AppDbContext _context;

        public OfficerDashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OfficerDashboardDto?> GetDashboardAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            // Step 1: Find the active Agriculture Officer.
            var officer = await _context.AgricultureOfficers
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    o => o.UserId == userId && o.IsActive,
                    cancellationToken);

            if (officer == null)
            {
                return null;
            }

            // Step 2: Filter recommendations by OfficerId.
            var recommendations = _context.Recommendations
                .AsNoTracking()
                .Where(r => r.OfficerId == officer.OfficerId);

            // Step 3: Calculate all counts in one database query.
            var statistics = await recommendations
                .GroupBy(r => 1)
                .Select(group => new
                {
                    Total = group.Count(),

                    Published = group.Count(
                        r => r.Status == "Published"),

                    Drafts = group.Count(
                        r => r.Status == "Draft"),

                    Archived = group.Count(
                        r => r.Status == "Archived")
                })
                .FirstOrDefaultAsync(cancellationToken);

            // Step 4: Retrieve the five latest recommendations.
            var recent = await recommendations
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.RecommendationId)
                .Take(5)
                .Select(r => new RecentRecommendationDto
                {
                    RecommendationId = r.RecommendationId,
                    Title = r.Title,
                    Category = r.Category,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync(cancellationToken);

            // Step 5: Create the dashboard response.
            return new OfficerDashboardDto
            {
                OfficerId = officer.OfficerId,
                FullName = officer.FullName,
                EmployeeNumber = officer.EmployeeNumber,
                Specialization = officer.Specialization,
                District = officer.District,

                TotalRecommendations = statistics?.Total ?? 0,
                PublishedRecommendations = statistics?.Published ?? 0,
                DraftRecommendations = statistics?.Drafts ?? 0,
                ArchivedRecommendations = statistics?.Archived ?? 0,

                RecentRecommendations = recent
            };
        }
    }
}
