using AgriConnectApi.DTOs.SupplyRequestReview;

namespace AgriConnectApi.IServices;

public interface ISupplyRequestReviewService
{
    string? ValidateReviewDecision(ReviewSupplyRequestDto dto);

    Task<IReadOnlyList<PendingSupplyRequestDto>>
        GetPendingAsync(CancellationToken cancellationToken = default);

    Task<SupplyRequestReviewDetailsDto?>
        GetDetailsAsync(
            int requestId,
            CancellationToken cancellationToken = default);

    Task<SupplyRequestReviewResponseDto>
        ReviewAsync(
            int requestId,
            int userId,
            ReviewSupplyRequestDto dto,
            CancellationToken cancellationToken = default);
}
