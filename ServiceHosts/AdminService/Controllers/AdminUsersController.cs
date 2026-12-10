
using AgriConnectApi.DTOs.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase
    {
        // GET /api/admin/users
        // Supports search, role and active status filters.
        [HttpGet]
        public IActionResult GetUsers(
            [FromQuery] AdminUserFilterDto filters)
        {
            // Input validation is handled automatically
            // by ApiController and DTO annotations.

            // AuthenticationService integration pending.
            // No fake records or successful responses.
            return StatusCode(
                StatusCodes.Status501NotImplemented,
                new
                {
                    message =
                        "User listing and filtering are pending " +
                        "AuthenticationService integration."
                });
        }

        // POST /api/admin/users/register-officer
        [HttpPost("register-officer")]
        public IActionResult RegisterOfficer(
            [FromBody] RegisterOfficerRequestDto request)
        {
            // Officer account registration requires
            // an authorized AuthenticationService endpoint.
            return StatusCode(
                StatusCodes.Status501NotImplemented,
                new
                {
                    message =
                        "Officer account registration is pending " +
                        "AuthenticationService integration."
                });
        }
    }
}
