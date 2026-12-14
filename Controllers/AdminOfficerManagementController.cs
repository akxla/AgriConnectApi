
using System.Net;
using AgriConnectApi.DTOs.Admin;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/admin/officers")]
    [Authorize(Roles = "Admin")]
    public class AdminOfficerManagementController : ControllerBase
    {
        private readonly IAdminOfficerManagementService _service;
        private readonly ILogger<AdminOfficerManagementController> _logger;

        public AdminOfficerManagementController(
            IAdminOfficerManagementService service,
            ILogger<AdminOfficerManagementController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // PATCH /api/admin/officers/2/status
        [HttpPatch("{officerId:int}/status")]
        public async Task<IActionResult> UpdateOfficerStatus(
            int officerId,
            [FromBody] UpdateOfficerStatusDto request)
        {
            if (officerId <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid Agriculture Officer ID."
                });
            }

            if (request == null || !request.IsActive.HasValue)
            {
                return BadRequest(new
                {
                    message = "IsActive is required."
                });
            }

            try
            {
                var officer = await _service.UpdateOfficerStatusAsync(
                    officerId,
                    request.IsActive.Value);

                if (officer == null)
                {
                    return NotFound(new
                    {
                        message = "Agriculture Officer not found."
                    });
                }

                return Ok(new
                {
                    message = officer.IsActive
                        ? "Agriculture Officer is active."
                        : "Agriculture Officer is inactive.",
                    data = officer
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    message = "Valid administrator authentication is required."
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "OfficerService request failed for officer {OfficerId}.",
                    officerId);

                if (ex.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return Unauthorized(new
                    {
                        message = "OfficerService rejected the authentication token."
                    });
                }

                if (ex.StatusCode == HttpStatusCode.Forbidden)
                {
                    return StatusCode(403, new
                    {
                        message = "OfficerService denied access."
                    });
                }

                return StatusCode(502, new
                {
                    message = "Unable to communicate with OfficerService."
                });
            }
            catch (OperationCanceledException)
                when (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogWarning(
                    "OfficerService request timed out for officer {OfficerId}.",
                    officerId);

                return StatusCode(504, new
                {
                    message = "OfficerService request timed out."
                });
            }
        }
    }
}
