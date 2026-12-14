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
        // Get the authenticated farmer's ID from the user claims.
        var farmerId = GetFarmerId();

        // Retrieve crop listings belonging to the current farmer.
        var result = await _cropListingService.GetMineAsync(farmerId, ct);

        // Return the farmer's crop listings.
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<CropListingResponseDto>> Create(
        [FromBody] CreateCropListingDto createDto,
        CancellationToken ct)
    {
        // Get the authenticated farmer's ID.
        var farmerId = GetFarmerId();

        // Create a new crop listing using the provided details.
        var created = await _cropListingService.CreateAsync(farmerId, createDto, ct);

        // Return HTTP 201 Created with the newly created crop listing.
        return CreatedAtAction(nameof(Browse), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<CropListingResponseDto>> Update(
        int id,
        [FromBody] UpdateCropListingDto updateDto,
        CancellationToken ct)
    {
        // Get the authenticated farmer's ID.
        var farmerId = GetFarmerId();

        // Update the specified crop listing.
        var updated = await _cropListingService.UpdateAsync(farmerId, id, updateDto, ct);

        // Return NotFound if the crop listing does not exist or is not accessible.
        if (updated == null)
        {
            return NotFound(new
            {
                message = "Crop listing not found."
            });
        }

        return Ok(updated);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<CropListingResponseDto>> Status(
        int id,
        [FromBody] UpdateCropListingStatusDto statusDto,
        CancellationToken ct)
    {
        // Get the authenticated farmer's ID.
        var farmerId = GetFarmerId();

        // Update the status of the specified crop listing.
        var updated = await _cropListingService.UpdateStatusAsync(farmerId, id, statusDto, ct);

        // Return NotFound if the crop listing does not exist or is not accessible.
        if (updated == null)
        {
            return NotFound(new
            {
                message = "Crop listing not found."
            });
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        // Get the authenticated farmer's ID.
        var farmerId = GetFarmerId();

        // Delete the specified crop listing.
        var deleted = await _cropListingService.DeleteAsync(farmerId, id, ct);

        // Return NotFound if the crop listing does not exist or is not accessible.
        if (!deleted)
        {
            return NotFound(new
            {
                message = "Crop listing not found."
            });
        }

        // Return HTTP 204 No Content when deletion is successful.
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
