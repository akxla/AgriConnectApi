using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supplier")]
public class SupplierDashboardController : ControllerBase
{
    private readonly ISupplierDashboardService _dashboardService;

    public SupplierDashboardController(ISupplierDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<SupplierDashboardSummaryDto>> GetDashboardSummary()
    {
        var supplierId = GetCurrentUserId();
        var summary = await _dashboardService.GetDashboardSummaryAsync(supplierId);
        return Ok(summary);
    }

    [HttpGet("notifications")]
    public async Task<ActionResult<NotificationResponseDto>> GetNotifications()
    {
        var supplierId = GetCurrentUserId();
        var notifications = await _dashboardService.GetNotificationsAsync(supplierId);
        return Ok(notifications);
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }
}