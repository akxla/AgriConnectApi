using AgriConnectApi.Data;
using AgriConnectApi.DTOs.QuotationVerification;
using AgriConnectApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services;

public class QuotationVerificationService
    : IQuotationVerificationService
{
    private readonly AppDbContext _context;

    private const int MaxRemarksLength = 500;

    public QuotationVerificationService(AppDbContext context)
    {
        _context = context;
    }

    public string? ValidateDecision(VerifyQuotationDto dto)
    {
        if (dto == null)
        {
            return "Verification details are required.";
        }

        if (dto.Decision != "Approved" &&
            dto.Decision != "Rejected")
        {
            return "Decision must be Approved or Rejected.";
        }

        dto.Remarks = string.IsNullOrWhiteSpace(dto.Remarks)
            ? null
            : dto.Remarks.Trim();

        if (dto.Remarks != null &&
            dto.Remarks.Length > MaxRemarksLength)
        {
            return "Remarks cannot exceed 500 characters.";
        }

        if (dto.Decision == "Rejected" &&
            string.IsNullOrWhiteSpace(dto.Remarks))
        {
            return "A rejection reason is required.";
        }

        return null;
    }

    public async Task<IReadOnlyList<PendingQuotationDto>>
        GetPendingAsync()
    {
        return await _context.Quotations
            .AsNoTracking()
            .Where(q => q.VerificationStatus == "Pending")
            .OrderByDescending(q => q.CreatedAt)
            .Select(q => new PendingQuotationDto
            {
                QuotationId = q.QuotationID,
                RequestId = q.RequestID,

                SupplierName = q.Supplier != null
                    ? q.Supplier.FirstName + " " + q.Supplier.LastName
                    : "Unknown Supplier",

                ProductName = q.Product != null
                    ? q.Product.ProductName
                    : "Unknown Product",

                RequestedItem = q.Request != null
                    ? q.Request.ItemName
                    : "Unknown Item",

                PricePerUnit = q.PricePerUnit,
                StockQuantity = q.StockQuantity,
                EstimatedDate = q.EstimatedDate,
                CreatedAt = q.CreatedAt,
                VerificationStatus = q.VerificationStatus
            })
            .ToListAsync();
    }

    public async Task<QuotationVerificationResponseDto> VerifyAsync(
        int quotationId,
        int userId,
        VerifyQuotationDto dto)
    {
        var validationError = ValidateDecision(dto);

        if (validationError != null)
        {
            throw new ArgumentException(validationError);
        }

        // Find the logged-in active officer.
        var officer = await _context.AgricultureOfficers
            .FirstOrDefaultAsync(o =>
                o.UserId == userId &&
                o.IsActive);

        if (officer == null)
        {
            throw new UnauthorizedAccessException(
                "No active Agricultural Officer profile is linked to this account."
            );
        }

        // Find the quotation.
        var quotation = await _context.Quotations
            .FirstOrDefaultAsync(q => q.QuotationID == quotationId);

        if (quotation == null)
        {
            throw new KeyNotFoundException(
                "Quotation was not found."
            );
        }

        // Prevent multiple verification decisions.
        if (quotation.VerificationStatus != "Pending")
        {
            throw new InvalidOperationException(
                "This quotation has already been verified."
            );
        }

        // Save officer decision.
        quotation.VerificationStatus = dto.Decision;
        quotation.VerifiedByOfficerId = officer.OfficerId;
        quotation.VerificationRemarks = dto.Remarks;
        quotation.VerifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new QuotationVerificationResponseDto
        {
            QuotationId = quotation.QuotationID,
            VerificationStatus = quotation.VerificationStatus,
            VerifiedByOfficerId = quotation.VerifiedByOfficerId,
            VerificationRemarks = quotation.VerificationRemarks,
            VerifiedAt = quotation.VerifiedAt
        };
    }
}