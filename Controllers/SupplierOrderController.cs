using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supplier")]
public class SupplierOrdersController : ControllerBase
{
    private readonly ISupplierOrderService _SupplierOrderService;

    public SupplierOrdersController(ISupplierOrderService SupplierOrderService)
    {
        _SupplierOrderService = SupplierOrderService;
    }

    [HttpGet]
    public async Task<ActionResult<List<SupplierOrderResponseDto>>> ViewMyOrders()
    {
        var supplierId = GetCurrentUserId();
        var orders = await _SupplierOrderService.ViewMyOrdersAsync(supplierId);
        return Ok(orders);
    }

    [HttpGet("{orderId}")]
    public async Task<ActionResult<SupplierOrderResponseDto>> GetOrderDetailsById(int orderId)
    {
        var supplierId = GetCurrentUserId();
        var order = await _SupplierOrderService.GetOrderDetailsByIdAsync(orderId, supplierId);

        if (order == null)
            return NotFound(new { message = "Order not found or not belongs to you." });

        return Ok(order);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<SupplierOrderResponseDto>>> GetOrdersByStatus(string status)
    {
        var supplierId = GetCurrentUserId();
        var orders = await _SupplierOrderService.GetOrdersByStatusAsync(supplierId, status);
        return Ok(orders);
    }

    [HttpPut("{orderId}/status")]
    public async Task<ActionResult<SupplierOrderResponseDto>> UpdateDeliveryStatus(int orderId, [FromBody] string status)
    {
        var supplierId = GetCurrentUserId();
        var order = await _SupplierOrderService.UpdateDeliveryStatusAsync(orderId, status, supplierId);

        if (order == null)
            return BadRequest(new { message = "Order not found, no permission, or invalid status." });

        return Ok(order);
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }
}