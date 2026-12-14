using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriConnectApi.DTOs.SupplyRequest;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;


[ApiController]
[Route("api/supply-requests")]
[Authorize(Roles = "Farmer")]
public class SupplyRequestsController : ControllerBase
{
    // Service responsible for handling supply request business logic.
    private readonly ISupplyRequestService _supplyRequestService;

    // Constructor injection to access the supply request service.
    public SupplyRequestsController(ISupplyRequestService supplyRequestService)
    {
        _supplyRequestService = supplyRequestService;
    }

    [HttpPost]
    public async Task<ActionResult<SupplyRequestResponseDto>> Create(
        [FromBody] CreateSupplyRequestDto createDto,
        CancellationToken ct)
    {
        try
        {
            // Get the authenticated farmer's ID and create a new supply request.
            var created = await _supplyRequestService.CreateAsync(
                GetFarmerId(), createDto, ct);

            // Return HTTP 201 Created with the newly created supply request.
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 if the farmer is not authorized.
            return Unauthorized(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            // Return HTTP 400 if the supplied request data is invalid.
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Return HTTP 400 if the requested operation cannot be performed.
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        try
        {
            // Retrieve all supply requests belonging to the current farmer.
            var result = await _supplyRequestService.GetMineAsync(GetFarmerId(), ct);

            // Return the farmer's supply requests.
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 if the farmer ID is invalid.
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> Get(
        int id,
        CancellationToken ct)
    {
        try
        {
            // Retrieve the specified supply request using the farmer ID.
            var request = await _supplyRequestService.GetAsync(
                GetFarmerId(), id, ct);

            // Return NotFound if the supply request does not exist or is not accessible.
            if (request == null)
            {
                return NotFound(new
                {
                    message = "Supply request not found."
                });
            }

            // Return the requested supply request.
            return Ok(request);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 if the farmer is not authorized.
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> Update(
        int id,
        [FromBody] UpdateSupplyRequestDto updateDto,
        CancellationToken ct)
    {
        try
        {
            // Update the specified supply request using the provided details.
            var updated = await _supplyRequestService.UpdateAsync(
                GetFarmerId(), id, updateDto, ct);

            // Return NotFound if the supply request does not exist or is not accessible.
            if (updated == null)
            {
                return NotFound(new
                {
                    message = "Supply request not found."
                });
            }

            // Return the updated supply request.
            return Ok(updated);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 if the farmer is not authorized.
            return Unauthorized(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            // Return HTTP 400 if the supplied update data is invalid.
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Return HTTP 400 if the requested update cannot be performed.
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        try
        {
            // Cancel the specified supply request.
            var cancelled = await _supplyRequestService.CancelAsync(
                GetFarmerId(), id, ct);

            // Return NotFound if the supply request does not exist or is not accessible.
            if (!cancelled)
            {
                return NotFound(new
                {
                    message = "Supply request not found."
                });
            }

            // Return HTTP 204 No Content when cancellation is successful.
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 if the farmer is not authorized.
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Return HTTP 400 if the cancellation cannot be performed.
            return BadRequest(new { message = ex.Message });
        }
    }

    private int GetFarmerId()
    {
        // Retrieve the farmer ID from the NameIdentifier or subject claim.
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue("sub");

        // Validate and convert the farmer ID into an integer.
        if (!int.TryParse(raw, out var id))
        {
            throw new UnauthorizedAccessException("Invalid farmer ID claim.");
        }

        return id;
    }
}
