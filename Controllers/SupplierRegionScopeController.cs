using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supplier")]
public class SupplierRegionScopesController : ControllerBase
{
    private readonly ISupplierRegionScopeService _SupplierscopeService;

    public SupplierRegionScopesController(ISupplierRegionScopeService scopeService)
    {
        _SupplierscopeService = scopeService;
    }

    

    [HttpPost("regions")]
    public async Task<ActionResult<RegionResponseDto>> AddNewRegion([FromBody] string newRegionName)
    {
        var region = await _SupplierscopeService.AddNewRegionAsync(newRegionName);

        if (region == null)
            return BadRequest(new { message = "Invalid region name or region already exists." });

        return Ok(region);
    }

    [HttpGet("regions")]
    public async Task<ActionResult<List<RegionResponseDto>>> GetAllRegions()
    {
        var regions = await _SupplierscopeService.GetAllRegionsAsync();
        return Ok(regions);
    }

    [HttpGet("regions/search")]
    public async Task<ActionResult<List<RegionResponseDto>>> SearchRegions([FromQuery] string searchphrase)
    {
        var regions = await _SupplierscopeService.SearchRegionsAsync(searchphrase);
        return Ok(regions);
    }



    [HttpPost("scope/{regionId}")]
    public async Task<IActionResult> AddRegionToSupplierScope(int regionId)
    {
        var supplierId = GetCurrentUserId();
        var added = await _SupplierscopeService.AddRegionToSupplierScopeAsync(supplierId, regionId);

        if (!added)
            return BadRequest(new { message = "Failed to add region to scope !! region not found or already added!!." });

        return Ok(new { message = "Region added to supplier scope." });
    }

    [HttpGet("scope")]
    public async Task<ActionResult<List<RegionResponseDto>>> GetAllMyRegionScopes()
    {
        var supplierId = GetCurrentUserId();
        var scopes = await _SupplierscopeService.GetAllMyRegionScopesAsync(supplierId);
        return Ok(scopes);
    }


    [HttpGet("scope/search")]
    public async Task<ActionResult<List<RegionResponseDto>>> SearchMyRegionScopes([FromQuery] string searchphrase)
    {
        var supplierId = GetCurrentUserId();
        var scopes = await _SupplierscopeService.SearchMyRegionScopesAsync(supplierId, searchphrase);
        return Ok(scopes);
    }

    [HttpDelete("scope/{regionId}")]
    public async Task<IActionResult> RemoveFromMyScope(int regionId)
    {
        var supplierId = GetCurrentUserId();
        var removed = await _SupplierscopeService.RemoveFromMyScopeAsync(supplierId, regionId);

        if (!removed)
            return NotFound(new { message = "No Region scope not found for this supplier." });

        return NoContent();
    }


    [HttpGet("scope/ismatching")]
    public async Task<ActionResult<bool>> IsInScope([FromQuery]string address)
    {
        var supplierId = GetCurrentUserId();
        var isInScope = await _SupplierscopeService.IsInScopeAsync(address,supplierId);

        return Ok(isInScope);
    }
    
    
    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }
}