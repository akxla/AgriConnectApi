using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "Farmer")]
public class DashboardController : ControllerBase
{
    // Service responsible for handling dashboard business logic.
    private readonly IDashboardService _dashboardService;

    // Constructor injection to access the dashboard service.
    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        try
        {
            // Get the authenticated farmer's ID 
            var farmerId = GetFarmerId();

            // Retrieve dashboard information
            var result = await _dashboardService.GetAsync(farmerId, ct);

            
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 not authorized.
            return Unauthorized(new
            {
                message = ex.Message
            });
        }
    }


    private int GetFarmerId()
    {
        // Retrieve the farmer ID from the NameIdentifier or subject claim.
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
