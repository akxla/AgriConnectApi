using System.Security.Claims;
using AgriConnectApi.DTOs.QuotationVerification;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/agricultureofficers/quotations")]
[Authorize(Roles = "Agricultural_Officer")]
public class QuotationVerificationController : ControllerBase
{
    private readonly IQuotationVerificationService _service;

    public QuotationVerificationController(
        IQuotationVerificationService service)
    {
        _service = service;
    }

    // GET: api/agricultureofficers/quotations/pending
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingQuotations()
    {
        var quotations = await _service.GetPendingAsync();

        return Ok(quotations);
    }

    // POST: api/agricultureofficers/quotations/5/verify
    [HttpPost("{quotationId:int}/verify")]
    public async Task<IActionResult> VerifyQuotation(
        int quotationId,
        [FromBody] VerifyQuotationDto dto)
    {
        if (quotationId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid quotation ID."
            });
        }

        var validationError = _service.ValidateDecision(dto);

        if (validationError != null)
        {
            return BadRequest(new
            {
                message = validationError
            });
        }

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(new
            {
                message = "Unable to identify the logged-in officer."
            });
        }

        var result = await _service.VerifyAsync(
            quotationId,
            userId,
            dto
        );

        return Ok(new
        {
            message = "Quotation verification completed successfully.",
            data = result
        });
    }
}