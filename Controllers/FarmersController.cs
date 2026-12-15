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
        try
        {
            // Get the farmer ID from the authenticated user's claims.
            var farmerId = GetFarmerId();

            // Retrieve using the farmer ID.
            var farmer = await _farmerService.GetAsync(farmerId, ct);

            if (farmer == null)
            {
                return NotFound(new
                {
                    message = "Farmer not found."
                });
            }

            return Ok(farmer);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPut("me")]
    public async Task<ActionResult<FarmerResponseDto>> Update(
        [FromBody] UpdateFarmerDto updateDto,
        CancellationToken ct)
    {
        try
        {
            var farmerId = GetFarmerId();

            // Update profile
            var updated = await _farmerService.UpdateAsync(farmerId, updateDto, ct);

            if (updated == null)
            {
                return NotFound(new
                {
                    message = "Farmer not found."
                });
            }

            return Ok(updated);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    private int GetFarmerId()
    {
        // Retrieve the user ID from the NameIdentifier claim or subject claim.
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue("sub");

        // Validate and convert the farmer ID into an int
        if (!int.TryParse(raw, out var id))
        {
            throw new UnauthorizedAccessException("Invalid farmer ID claim.");
        }

        return id;
    }
}