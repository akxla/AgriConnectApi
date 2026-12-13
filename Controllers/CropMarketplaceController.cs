using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CropMarketplaceController : ControllerBase
{
    private readonly ICropMarketplaceService _cropMarketplaceService;

    public CropMarketplaceController(ICropMarketplaceService cropMarketplaceService)
    {
        _cropMarketplaceService = cropMarketplaceService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CropMarketResponseDto>>> GetAllAvailableCropListings()
    {
        var listings = await _cropMarketplaceService.GetAllAvailableCropListingAsync();
        return Ok(listings);
    }

    [HttpGet("{cropListId}")]
    public async Task<ActionResult<CropMarketResponseDto>> GetAvailableCropListingById(int cropListId)
    {
        var listing = await _cropMarketplaceService.GetAvailableCropListingByIdAsync(cropListId);

        if (listing == null)
            return NotFound(new { message = "This crop listing not found to be available." });

        return Ok(listing);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<CropMarketResponseDto>>> SearchAvailableCropListings([FromQuery] string searchPhrase)
    {
        var listings = await _cropMarketplaceService.SearchAvailableCropListingAsync(searchPhrase);
        return Ok(listings);
    }
}