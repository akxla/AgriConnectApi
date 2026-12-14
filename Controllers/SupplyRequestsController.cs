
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
        // Get the authenticated farmer's ID from the user claims.
        var farmerId = GetFarmerId();

        // Create a new supply request using the provided details.
        var created = await _supplyRequestService.CreateAsync(farmerId, createDto, ct);

        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        // Get the authenticated farmer's ID.
        var farmerId = GetFarmerId();

        // Retrieve all supply requests belonging to the current farmer.
        var result = await _supplyRequestService.GetMineAsync(farmerId, ct);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> Get(
        int id,
        CancellationToken ct)
    {
        // Get the authenticated farmer's ID.
        var farmerId = GetFarmerId();

        // Retrieve the specified supply request.
        var request = await _supplyRequestService.GetAsync(farmerId, id, ct);

        // Return NotFound if the supply request does not exist or is not accessible.
        if (request == null)
        {
            return NotFound(new
            {
                message = "Supply request not found."
            });
        }

        return Ok(request);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> Update(
        int id,
        [FromBody] UpdateSupplyRequestDto updateDto,
        CancellationToken ct)
    {
        // Get the authenticated farmer's ID.
        var farmerId = GetFarmerId();

        // Update the specified supply request.
        var updated = await _supplyRequestService.UpdateAsync(farmerId, id, updateDto, ct);

        // Return NotFound if the supply request does not exist or is not accessible.
        if (updated == null)
        {
            return NotFound(new
            {
                message = "Supply request not found."
            });
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        // Get the authenticated farmer's ID.
        var farmerId = GetFarmerId();

        // Cancel the specified supply request.
        var cancelled = await _supplyRequestService.CancelAsync(farmerId, id, ct);

        // Return NotFound if the supply request does not exist or is not accessible.
        if (!cancelled)
        {
            return NotFound(new
            {
                message = "Supply request not found."
            });
        }

        return NoContent();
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
