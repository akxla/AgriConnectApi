using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supplier")]
public class QuotationsController : ControllerBase
{
    private readonly IQuotationService _quotationService;

    public QuotationsController(IQuotationService quotationService)
    {
        _quotationService = quotationService;
    }

    // Supply Requests things

    [HttpGet("requests")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> ViewAvailableRequests()
    {
        var supplierId = GetCurrentUserId();
        var requests = await _quotationService.ViewAvailableRequestsAsync(supplierId);
        return Ok(requests);
    }

    [HttpGet("requests/{requestId}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> GetRequestsDetailsById(int requestId)
    {
        var supplierId = GetCurrentUserId();
        var request = await _quotationService.GetRequestsDetailsByIdAsync(requestId, supplierId);

        if (request == null)
            return NotFound(new { message = "No supply requst or (!) outside your scope regions ." });

        return Ok(request);
    }

    [HttpGet("requests/search")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> SearchRequests([FromQuery] string searchPhrase)
    {
        var supplierId = GetCurrentUserId();
        var requests = await _quotationService.SearchRequestsAsync(searchPhrase, supplierId);
        return Ok(requests);
    }

    //quotation things



    [HttpPost("requests/{requestID}/products/{productId}")]
    public async Task<ActionResult<QuotationResponseDto>> CreateQuotation(int requestID,int productId,[FromBody] MakeAQuoteToARequestDto quotationDto)
    {
        var supplierId = GetCurrentUserId();
        var quotation = await _quotationService.CreateQuotationAsync(requestID, productId, quotationDto, supplierId);

        if (quotation == null)
            return BadRequest(new { message = "Failed to create quotation. Check request scope region.." });

        return CreatedAtAction(nameof(ViewQuotationDetailsById), new { quotationId = quotation.QuotationID }, quotation);
    }

    [HttpGet("quotations")]
    public async Task<ActionResult<List<QuotationResponseDto>>> ViewMyQuotations()
    {
        var supplierId = GetCurrentUserId();
        var quotations = await _quotationService.ViewMyQuotationsAsync(supplierId);
        return Ok(quotations);
    }

    [HttpGet("quotations/status/{status}")]
    public async Task<ActionResult<List<QuotationResponseDto>>> ViewMyQuotationsByStatus(string status)
    {
        var supplierId = GetCurrentUserId();
        var quotations = await _quotationService.ViewMyQuotationsByStatusAsync(supplierId, status);
        return Ok(quotations);
    }

    [HttpGet("{quotationId}")]
    public async Task<ActionResult<QuotationResponseDto>> ViewQuotationDetailsById(int quotationId)
    {
        var supplierId = GetCurrentUserId();
        var quotation = await _quotationService.ViewQuotationDetailsByIdAsync(quotationId, supplierId);

        if (quotation == null)
            return NotFound(new { message = "Quotation not found or not yours to see." });

        return Ok(quotation);
    }
//only for pending 
    [HttpPut("{quotationId}")]
    public async Task<ActionResult<QuotationResponseDto>> UpdateQuotation(int quotationId,[FromBody] MakeAQuoteToARequestDto quotationRequest)
    {
        var supplierId = GetCurrentUserId();
        var updated = await _quotationService.UpdateQuotationAsync(quotationId, quotationRequest, supplierId);

        if (updated == null)
            return BadRequest(new { message = "Could not update quotation (!) not found, no permission, or already approved or rejuected ." });

        return Ok(updated);
    }

    [HttpDelete("{quotationId}")]
    public async Task<IActionResult> DeleteQuotation(int quotationId)
    {
        var supplierId = GetCurrentUserId();
        var deleted = await _quotationService.DeleteQuotationAsync(quotationId, supplierId);

        if (!deleted)
            return BadRequest(new { message = "Could not delete quotation (!) not found, no permission, or already approved or rejected ." });

        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }
}