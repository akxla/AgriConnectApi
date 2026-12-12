
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AgriConnectApi.DTOs.Recommendation;

namespace AgriConnectApi.IServices
{
    public enum RecommendationResultStatus
    {
        Success,
        OfficerUnavailable,
        NotFound,
        InvalidInput,
        Archived,
        AlreadyArchived
    }

    public sealed record RecommendationResult(
        RecommendationResultStatus Status,
        RecommendationResponseDto? Recommendation = null,
        IReadOnlyList<RecommendationResponseDto>? Recommendations = null,
        string? Error = null
    );

    public interface IRecommendationService
    {
        Task<IReadOnlyList<RecommendationResponseDto>>
            GetPublishedAsync(
                CancellationToken cancellationToken = default);

        Task<RecommendationResponseDto?> GetPublishedByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<RecommendationResult> GetMineAsync(
            int userId,
            CancellationToken cancellationToken = default);

        Task<RecommendationResult> CreateAsync(
            int userId,
            CreateRecommendationDto dto,
            CancellationToken cancellationToken = default);

        Task<RecommendationResult> UpdateAsync(
            int userId,
            int recommendationId,
            UpdateRecommendationDto dto,
            CancellationToken cancellationToken = default);

        Task<RecommendationResult> ArchiveAsync(
            int userId,
            int recommendationId,
            CancellationToken cancellationToken = default);
    }
}
