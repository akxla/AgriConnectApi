using System.Security.Claims;
using AgriConnectApi.DTOs.SupplyRequestReview;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/agricultureofficers/supplyrequests")]
[Authorize(Roles = "Agricultural_Officer")]
public class SupplyRequestReviewController : ControllerBase
{
    private readonly ISupplyRequestReviewService _service;

    public SupplyRequestReviewController(
        ISupplyRequestReviewService service)
    {
        _service = service;
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingRequests(
        CancellationToken cancellationToken)
    {
        var requests = await _service.GetPendingAsync(cancellationToken);
        return Ok(requests);
    }

    [HttpGet("{requestId:int}")]
    public async Task<IActionResult> GetRequestDetails(
        int requestId,
        CancellationToken cancellationToken)
    {
        if (requestId <= 0)
            return BadRequest(new { message = "Invalid supply request ID." });

        var request = await _service.GetDetailsAsync(
            requestId,
            cancellationToken);

        if (request == null)
            return NotFound(new { message = "Supply request not found." });

        return Ok(request);
    }

    [HttpPost("{requestId:int}/review")]
    public async Task<IActionResult> ReviewRequest(
        int requestId,
        [FromBody] ReviewSupplyRequestDto dto,
        CancellationToken cancellationToken)
    {
        if (requestId <= 0)
            return BadRequest(new { message = "Invalid supply request ID." });

        var validationError = _service.ValidateReviewDecision(dto);

        if (validationError != null)
            return BadRequest(new { message = validationError });

        var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(claimValue, out int userId))
            return Unauthorized(new { message = "Invalid user identity." });

        try
        {
            var result = await _service.ReviewAsync(
                requestId,
                userId,
                dto,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
