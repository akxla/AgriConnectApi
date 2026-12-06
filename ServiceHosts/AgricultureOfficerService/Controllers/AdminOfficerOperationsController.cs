
using AgriConnectApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/internal/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminOfficerOperationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminOfficerOperationsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("officers")]
        public async Task<IActionResult> GetAllOfficers(
            CancellationToken cancellationToken)
        {
            var officers = await _context.AgricultureOfficers
                .AsNoTracking()
                .OrderBy(o => o.FullName)
                .Select(o => new
                {
                    o.OfficerId,
                    o.UserId,
                    o.FullName,
                    o.EmployeeNumber,
                    o.Specialization,
                    o.District,
                    o.Office,
                    o.ContactNumber,
                    o.IsActive,
                    o.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Ok(officers);
        }

        [HttpGet("officers/{officerId:int}")]
        public async Task<IActionResult> GetOfficerById(
            int officerId,
            CancellationToken cancellationToken)
        {
            if (officerId <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid Agriculture Officer ID."
                });
            }

            var officer = await _context.AgricultureOfficers
                .AsNoTracking()
                .Where(o => o.OfficerId == officerId)
                .Select(o => new
                {
                    o.OfficerId,
                    o.UserId,
                    o.FullName,
                    o.EmployeeNumber,
                    o.Specialization,
                    o.District,
                    o.Office,
                    o.ContactNumber,
                    o.IsActive,
                    o.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (officer == null)
            {
                return NotFound(new
                {
                    message = "Agriculture Officer not found."
                });
            }

            return Ok(officer);
        }

        [HttpPatch("officers/{officerId:int}/status")]
        public async Task<IActionResult> UpdateOfficerStatus(
            int officerId,
            [FromBody] UpdateOfficerStatusRequest request,
            CancellationToken cancellationToken)
        {
            if (officerId <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid Agriculture Officer ID."
                });
            }

            if (request.IsActive == null)
            {
                return BadRequest(new
                {
                    message = "IsActive is required."
                });
            }

            var officer = await _context.AgricultureOfficers
                .FirstOrDefaultAsync(
                    o => o.OfficerId == officerId,
                    cancellationToken);

            if (officer == null)
            {
                return NotFound(new
                {
                    message = "Agriculture Officer not found."
                });
            }

            officer.IsActive = request.IsActive.Value;

            await _context.SaveChangesAsync(cancellationToken);

            return Ok(new
            {
                officer.OfficerId,
                officer.UserId,
                officer.FullName,
                officer.EmployeeNumber,
                officer.Specialization,
                officer.District,
                officer.Office,
                officer.ContactNumber,
                officer.IsActive,
                officer.CreatedAt
            });
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard(
            CancellationToken cancellationToken)
        {
            var totalOfficers = await _context.AgricultureOfficers
                .CountAsync(cancellationToken);

            var activeOfficers = await _context.AgricultureOfficers
                .CountAsync(
                    o => o.IsActive,
                    cancellationToken);

            var totalRecommendations = await _context.Recommendations
                .CountAsync(cancellationToken);

            var publishedRecommendations = await _context.Recommendations
                .CountAsync(
                    r => r.Status == "Published",
                    cancellationToken);

            var draftRecommendations = await _context.Recommendations
                .CountAsync(
                    r => r.Status == "Draft",
                    cancellationToken);

            var archivedRecommendations = await _context.Recommendations
                .CountAsync(
                    r => r.Status == "Archived",
                    cancellationToken);

            return Ok(new
            {
                TotalOfficers = totalOfficers,
                ActiveOfficers = activeOfficers,
                InactiveOfficers = totalOfficers - activeOfficers,
                TotalRecommendations = totalRecommendations,
                PublishedRecommendations = publishedRecommendations,
                DraftRecommendations = draftRecommendations,
                ArchivedRecommendations = archivedRecommendations,
                GeneratedAtUtc = DateTime.UtcNow
            });
        }
    }

    public class UpdateOfficerStatusRequest
    {
        public bool? IsActive { get; set; }
    }
}
