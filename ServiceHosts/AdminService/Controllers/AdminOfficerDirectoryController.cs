
using System.Net;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/admin/officers")]
    [Authorize(Roles = "Admin")]
    public class AdminOfficerDirectoryController : ControllerBase
    {
        private readonly IAdminOfficerDirectoryService _service;
        private readonly ILogger<AdminOfficerDirectoryController> _logger;

        public AdminOfficerDirectoryController(
            IAdminOfficerDirectoryService service,
            ILogger<AdminOfficerDirectoryController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET /api/admin/officers
        [HttpGet]
        public async Task<IActionResult> GetAllOfficers()
        {
            try
            {
                var officers = await _service.GetAllOfficersAsync();

                return Ok(officers);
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
                return HandleOfficerServiceError(ex);
            }
            catch (OperationCanceledException)
                when (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                return HandleTimeout();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(
                    ex,
                    "Invalid response while retrieving officer directory.");

                return StatusCode(502, new
                {
                    message = "OfficerService returned an invalid response."
                });
            }
        }

        // GET /api/admin/officers/2
        [HttpGet("{officerId:int}")]
        public async Task<IActionResult> GetOfficerById(int officerId)
        {
            if (officerId <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid Agriculture Officer ID."
                });
            }

            try
            {
                var officer = await _service.GetOfficerByIdAsync(officerId);

                if (officer == null)
                {
                    return NotFound(new
                    {
                        message = "Agriculture Officer not found."
                    });
                }

                return Ok(officer);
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
                return HandleOfficerServiceError(ex);
            }
            catch (OperationCanceledException)
                when (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                return HandleTimeout();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(
                    ex,
                    "Invalid response for officer {OfficerId}.",
                    officerId);

                return StatusCode(502, new
                {
                    message = "OfficerService returned an invalid response."
                });
            }
        }

        private IActionResult HandleOfficerServiceError(
            HttpRequestException ex)
        {
            _logger.LogError(
                ex,
                "Unable to retrieve information from OfficerService.");

            if (ex.StatusCode == HttpStatusCode.Unauthorized ||
                ex.StatusCode == HttpStatusCode.Forbidden)
            {
                return StatusCode(502, new
                {
                    message =
                        "OfficerService rejected the forwarded credentials."
                });
            }

            return StatusCode(502, new
            {
                message = "OfficerService is currently unavailable."
            });
        }

        private IActionResult HandleTimeout()
        {
            _logger.LogWarning(
                "OfficerService directory request timed out.");

            return StatusCode(504, new
            {
                message = "OfficerService request timed out."
            });
        }
    }
}
