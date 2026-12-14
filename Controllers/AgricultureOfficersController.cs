
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using AgriConnectApi.DTOs.AgricultureOfficer;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/agricultureofficers")]
    [Authorize(Roles = "Agricultural_Officer")]
    public class AgricultureOfficersController : ControllerBase
    {
        private readonly IOfficerProfileService _profileService;

        public AgricultureOfficersController(
            IOfficerProfileService profileService)
        {
            _profileService = profileService;
        }

        // GET: api/agricultureofficers/me
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile(
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (userId == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid user identity."
                });
            }

            var result = await _profileService.GetMyProfileAsync(
                userId.Value,
                cancellationToken);

            return result.Status switch
            {
                OfficerProfileResultStatus.Success =>
                    Ok(result.Profile),

                OfficerProfileResultStatus.NotFound =>
                    NotFound(new
                    {
                        message = "Agriculture Officer profile not found."
                    }),

                OfficerProfileResultStatus.Inactive =>
                    StatusCode(403, new
                    {
                        message = "Officer profile is inactive."
                    }),

                _ => StatusCode(500, new
                {
                    message = "Unexpected profile result."
                })
            };
        }

        // PUT: api/agricultureofficers/me
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile(
            [FromBody] UpdateOfficerProfileDto dto,
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (userId == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid user identity."
                });
            }

            var result = await _profileService.UpdateMyProfileAsync(
                userId.Value,
                dto,
                cancellationToken);

            return result.Status switch
            {
                OfficerProfileResultStatus.Success =>
                    Ok(new
                    {
                        message = "Officer profile updated successfully.",
                        profile = result.Profile
                    }),

                OfficerProfileResultStatus.NotFound =>
                    NotFound(new
                    {
                        message = "Agriculture Officer profile not found."
                    }),

                OfficerProfileResultStatus.Inactive =>
                    StatusCode(403, new
                    {
                        message = "Officer profile is inactive."
                    }),

                OfficerProfileResultStatus.InvalidFullName =>
                    BadRequest(new
                    {
                        message = "Full name is required."
                    }),

                _ => StatusCode(500, new
                {
                    message = "Unexpected profile result."
                })
            };
        }

        private int? GetCurrentUserId()
        {
            string? value = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(value, out int userId)
                ? userId
                : null;
        }
    }
}

