using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using AgriConnectApi.DTOs.Farmer;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;


[ApiController]
[Route("api/farmers")]
[Authorize(Roles = "Farmer")]
public class FarmersController : ControllerBase
{
    // Service responsible for handling farmer-related business logic.
    private readonly IFarmerService _farmerService;

    // Constructor injection to access the farmer service.
    public FarmersController(IFarmerService farmerService)
    {
        _farmerService = farmerService;
    }

    [HttpGet("me")]
    public async Task<ActionResult<FarmerResponseDto>> Me(CancellationToken ct)
    {
        // Get the farmer ID from the authenticated user's claims.
        var farmerId = GetFarmerId();

        // Retrieve the farmer profile using the farmer ID.
        var farmer = await _farmerService.GetAsync(farmerId, ct);

        // Return NotFound if the farmer does not exist.
        if (farmer == null)
        {
            return NotFound(new
            {
                message = "Farmer not found."
            });
        }

        // Return the farmer profile details.
        return Ok(farmer);
    }

    [HttpPut("me")]
    public async Task<ActionResult<FarmerResponseDto>> Update(
        [FromBody] UpdateFarmerDto updateDto,
        CancellationToken ct)
    {
        // Get the farmer ID from the authenticated user's claims.
        var farmerId = GetFarmerId();

        // Update the farmer profile using the provided details.
        var updated = await _farmerService.UpdateAsync(farmerId, updateDto, ct);

        // Return NotFound if the farmer does not exist.
        if (updated == null)
        {
            return NotFound(new
            {
                message = "Farmer not found."
            });
        }

        // Return the updated farmer profile.
        return Ok(updated);
    }

    private int GetFarmerId()
    {
        // Retrieve the user ID from the NameIdentifier claim or subject claim.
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
