
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

using AgriConnectApi.IServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/agricultureofficers/dashboard")]
    [Authorize(Roles = "Agricultural_Officer")]
    public class OfficerDashboardController : ControllerBase
    {
        private readonly IOfficerDashboardService _dashboardService;

        public OfficerDashboardController(
            IOfficerDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET: api/agricultureofficers/dashboard
        [HttpGet]
        public async Task<IActionResult> GetDashboard(
            CancellationToken cancellationToken)
        {
            // Step 1: Retrieve authenticated UserId.
            string? claimValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimValue, out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user identity."
                });
            }

            // Step 2: Request dashboard data from the service.
            var dashboard = await _dashboardService
                .GetDashboardAsync(
                    userId,
                    cancellationToken);

            // Step 3: Check whether an active Officer exists.
            if (dashboard == null)
            {
                return NotFound(new
                {
                    message =
                        "Active Agriculture Officer profile not found."
                });
            }

            // Step 4: Return dashboard statistics.
            return Ok(dashboard);
        }
    }
}

