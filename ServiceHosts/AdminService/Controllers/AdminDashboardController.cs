
using System.Net;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/admin/dashboard")]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IAdminDashboardService _service;
        private readonly ILogger<AdminDashboardController> _logger;

        public AdminDashboardController(
            IAdminDashboardService service,
            ILogger<AdminDashboardController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET /api/admin/dashboard
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                var dashboard = await _service.GetDashboardAsync();

                return Ok(dashboard);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    message = "Administrator authentication is required."
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to retrieve dashboard from OfficerService.");

                if (ex.StatusCode == HttpStatusCode.Unauthorized ||
                    ex.StatusCode == HttpStatusCode.Forbidden)
                {
                    return StatusCode(502, new
                    {
                        message =
                            "OfficerService rejected the forwarded " +
                            "administrator credentials."
                    });
                }

                return StatusCode(502, new
                {
                    message =
                        "Dashboard statistics are temporarily unavailable."
                });
            }
            catch (OperationCanceledException)
                when (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogWarning(
                    "Dashboard request to OfficerService timed out.");

                return StatusCode(504, new
                {
                    message = "Dashboard service request timed out."
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(
                    ex,
                    "OfficerService returned an invalid dashboard response.");

                return StatusCode(502, new
                {
                    message = "Invalid response received from OfficerService."
                });
            }
        }
    }
}
