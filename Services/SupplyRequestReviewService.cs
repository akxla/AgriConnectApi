using AgriConnectApi.Data;
using AgriConnectApi.DTOs.SupplyRequestReview;
using AgriConnectApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services;

public class SupplyRequestReviewService : ISupplyRequestReviewService
{
    private readonly AppDbContext _context;

    private const int MaxRemarksLength = 500;

    public SupplyRequestReviewService(AppDbContext context)
    {
        _context = context;
    }

    public string? ValidateReviewDecision(ReviewSupplyRequestDto dto)
    {
        if (dto == null)
            return "Review details are required.";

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

    public async Task<IReadOnlyList<PendingSupplyRequestDto>>
        GetPendingAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SupplyRequests
            .AsNoTracking()
            .Where(r => r.Status == "Pending")
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(r => new PendingSupplyRequestDto
            {
                SupplyRequestId = r.Id,
                FarmerId = r.FarmerId,
                RequestStatus = r.Status,
                RequestedAt = r.CreatedAtUtc,
                ProductName = r.ItemName,
                Quantity = r.Quantity
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<SupplyRequestReviewDetailsDto?>
        GetDetailsAsync(
            int requestId,
            CancellationToken cancellationToken = default)
    {
        return await _context.SupplyRequests
            .AsNoTracking()
            .Where(r => r.Id == requestId)
            .Select(r => new SupplyRequestReviewDetailsDto
            {
                SupplyRequestId = r.Id,
                FarmerId = r.FarmerId,
                RequestStatus = r.Status,
                ProductName = r.ItemName,
                Quantity = r.Quantity,
                Unit = r.Unit,
                DeliveryLocation = r.DeliveryLocation,
                PreferredDate = r.PreferredDate,
                RequestedAt = r.CreatedAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<SupplyRequestReviewResponseDto>
        ReviewAsync(
            int requestId,
            int userId,
            ReviewSupplyRequestDto dto,
            CancellationToken cancellationToken = default)
    {
        var validationError = ValidateReviewDecision(dto);

        if (validationError != null)
            throw new ArgumentException(validationError);

        var officer = await _context.AgricultureOfficers
            .FirstOrDefaultAsync(
                o => o.UserId == userId && o.IsActive,
                cancellationToken);

        if (officer == null)
        {
            throw new UnauthorizedAccessException(
                "No active Agricultural Officer profile is linked to this account.");
        }

        var request = await _context.SupplyRequests
            .FirstOrDefaultAsync(
                r => r.Id == requestId,
                cancellationToken);

        if (request == null)
            throw new KeyNotFoundException("Supply request was not found.");

        if (request.Status != "Pending")
        {
            throw new InvalidOperationException(
                "This supply request has already been reviewed or is no longer pending.");
        }

        request.Status = dto.Decision;
        request.ReviewedByOfficerId = officer.OfficerId;
        request.ReviewRemarks = dto.Remarks;
        request.ReviewedAt = DateTime.UtcNow;
        request.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new SupplyRequestReviewResponseDto
        {
            SupplyRequestId = request.Id,
            ReviewStatus = request.Status,
            ReviewedByOfficerId = request.ReviewedByOfficerId,
            ReviewRemarks = request.ReviewRemarks,
            ReviewedAt = request.ReviewedAt
        };
    }
}
