using AgriConnectApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/admin/monitoring")]
    [Authorize(Roles = "Admin")]
    public class AdminMonitoringController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminMonitoringController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("audit-logs")]
        public async Task<IActionResult> GetAuditLogs(
            CancellationToken cancellationToken)
        {
            var logs = await _context.AdminAuditLogs
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAtUtc)
                .Take(100)
                .Select(x => new
                {
                    x.AuditLogId,
                    x.Action,
                    x.AdminUserId,
                    x.OfficerId,
                    x.PreviousStatus,
                    x.NewStatus,
                    x.CreatedAtUtc
                })
                .ToListAsync(cancellationToken);

            return Ok(logs);
        }
    }
}
