using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriConnectApi.DTOs.Order;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;


[ApiController]
[Route("api/orders")]
[Authorize(Roles = "Farmer")]
public class OrdersController : ControllerBase
{
    // Service responsible for handling order business logic.
    private readonly IOrderService _orderService;

    // Constructor injection to access the order service.
    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("confirm")]
    public async Task<ActionResult<OrderResponseDto>> Confirm(
        [FromBody] ConfirmOrderDto confirmDto,
        CancellationToken ct)
    {
        try
        {
            // Get the authenticated farmer's ID and confirm the order.
            var result = await _orderService.ConfirmAsync(
                GetFarmerId(), confirmDto, ct);

            
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 if not authorized.
            return Unauthorized(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            // Return HTTP 404 if does not exist.
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Return HTTP 400 if cannot be confirmed.
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            // Return HTTP 400 if details are invalid.
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        try
        {
            // Retrieve all orders farmer.
            var result = await _orderService.GetMineAsync(GetFarmerId(), ct);

            //order history.
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 not authorized.
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponseDto>> Get(
        int id,
        CancellationToken ct)
    {
        try
        {
            // Retrieve using the authenticated farmer's ID.
            var order = await _orderService.GetAsync(GetFarmerId(), id, ct);

            
            if (order == null)
            {
                return NotFound(new
                {
                    message = "Order not found."
                });
            }

           
            return Ok(order);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 not authorized.
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        try
        {
            // Cancel the specified order.
            var cancelled = await _orderService.CancelAsync(
                GetFarmerId(), id, ct);

            
            if (!cancelled)
            {
                return NotFound(new
                {
                    message = "Order not found."
                });
            }

            // Return HTTP 204  successful.
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            // Return HTTP 401 not authorized.
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Return HTTP 400 if cancellation fails.
            return BadRequest(new { message = ex.Message });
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
