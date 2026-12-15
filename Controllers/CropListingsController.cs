using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriConnectApi.DTOs.CropListing;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/crop-listings")]
public class CropListingsController : ControllerBase
{
    // Service responsible for handling crop listing business logic.
    private readonly ICropListingService _cropListingService;

    // Constructor injection to access the crop listing service.
    public CropListingsController(ICropListingService cropListingService)
    {
        _cropListingService = cropListingService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Browse(CancellationToken ct)
    {
        // Retrieve all available crop listings.
        var result = await _cropListingService.BrowseAsync(ct);

        // Return the crop listings.
        return Ok(result);
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        try
        {
            // Get the authenticated farmer's ID from the user claims.
            var farmerId = GetFarmerId();

            // Retrieve crop listings belonging to the current farmer.
            var result = await _cropListingService.GetMineAsync(farmerId, ct);

            // Return the farmer's crop listings.
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<CropListingResponseDto>> Create(
        [FromBody] CreateCropListingDto createDto,
        CancellationToken ct)
    {
        try
        {
            // Get the authenticated farmer's ID.
            var farmerId = GetFarmerId();

            // Create a new crop listing using the provided details.
            var created = await _cropListingService.CreateAsync(farmerId, createDto, ct);

            // Return HTTP 201 Created with the newly created crop listing.
            return CreatedAtAction(nameof(Browse), new { id = created.Id }, created);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<CropListingResponseDto>> Update(
        int id,
        [FromBody] UpdateCropListingDto updateDto,
        CancellationToken ct)
    {
        try
        {
            var farmerId = GetFarmerId();

            // Update the specified crop listing.
            var updated = await _cropListingService.UpdateAsync(farmerId, id, updateDto, ct);

            if (updated == null)
            {
                return NotFound(new
                {
                    message = "Crop listing not found."
                });
            }

            return Ok(updated);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<CropListingResponseDto>> Status(
        int id,
        [FromBody] UpdateCropListingStatusDto statusDto,
        CancellationToken ct)
    {
        try
        {
            var farmerId = GetFarmerId();

            // Update the status of the specified crop listing.
            var updated = await _cropListingService.UpdateStatusAsync(farmerId, id, statusDto, ct);

            if (updated == null)
            {
                return NotFound(new
                {
                    message = "Crop listing not found."
                });
            }

            return Ok(updated);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            // Get the authenticated farmer's ID.
            var farmerId = GetFarmerId();

            // Delete crop listing (soft delete).
            var deleted = await _cropListingService.DeleteAsync(farmerId, id, ct);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Crop listing not found."
                });
            }

            // Return HTTP 204 if successful.
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private int GetFarmerId()
    {
        // Retrieve the farmer ID
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue("sub");

        // Validate and convert the farmer ID into an int.
        if (!int.TryParse(raw, out var id))
        {
            throw new UnauthorizedAccessException("Invalid farmer ID claim.");
        }

        return id;
    }
}