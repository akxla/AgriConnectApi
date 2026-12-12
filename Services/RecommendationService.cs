
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AgriConnectApi.Data;
using AgriConnectApi.DTOs.Recommendation;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly AppDbContext _context;

        public RecommendationService(AppDbContext context)
        {
            _context = context;
        }

        // Get all published recommendations.
        public async Task<IReadOnlyList<RecommendationResponseDto>>
            GetPublishedAsync(
                CancellationToken cancellationToken = default)
        {
            return await ProjectToDto(
                _context.Recommendations
                    .AsNoTracking()
                    .Where(r => r.Status == "Published")
                    .OrderByDescending(r => r.CreatedAt))
                .ToListAsync(cancellationToken);
        }

        // Get one published recommendation by ID.
        public async Task<RecommendationResponseDto?>
            GetPublishedByIdAsync(
                int id,
                CancellationToken cancellationToken = default)
        {
            return await ProjectToDto(
                _context.Recommendations
                    .AsNoTracking()
                    .Where(r =>
                        r.RecommendationId == id &&
                        r.Status == "Published"))
                .FirstOrDefaultAsync(cancellationToken);
        }

        // Get recommendations belonging to the logged-in officer.
        public async Task<RecommendationResult> GetMineAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var officer = await GetActiveOfficerAsync(
                userId, cancellationToken);

            if (officer == null)
            {
                return new RecommendationResult(
                    RecommendationResultStatus.OfficerUnavailable);
            }

            var recommendations = await ProjectToDto(
                _context.Recommendations
                    .AsNoTracking()
                    .Where(r => r.OfficerId == officer.OfficerId)
                    .OrderByDescending(r => r.CreatedAt))
                .ToListAsync(cancellationToken);

            return new RecommendationResult(
                RecommendationResultStatus.Success,
                Recommendations: recommendations);
        }

        // Create a new recommendation.
        public async Task<RecommendationResult> CreateAsync(
            int userId,
            CreateRecommendationDto dto,
            CancellationToken cancellationToken = default)
        {
            var officer = await GetActiveOfficerAsync(
                userId, cancellationToken);

            if (officer == null)
            {
                return new RecommendationResult(
                    RecommendationResultStatus.OfficerUnavailable);
            }

            string title = dto.Title?.Trim() ?? string.Empty;
            string description = dto.Description?.Trim()
                ?? string.Empty;
            string? category = NormalizeOptional(dto.Category);

            string? validationError = ValidateContent(
                title, description, category);

            if (validationError != null)
            {
                return Invalid(validationError);
            }

            if (dto.Status != "Draft" &&
                dto.Status != "Published")
            {
                return Invalid(
                    "Status must be Draft or Published.");
            }

            var recommendation = new Recommendation
            {
                OfficerId = officer.OfficerId,
                Title = title,
                Description = description,
                Category = category,
                Status = dto.Status,
                CreatedAt = DateTime.UtcNow
            };

            _context.Recommendations.Add(recommendation);

            await _context.SaveChangesAsync(cancellationToken);

            return new RecommendationResult(
                RecommendationResultStatus.Success,
                Recommendation: ToDto(recommendation));
        }

        // Update an existing recommendation owned by the officer.
        public async Task<RecommendationResult> UpdateAsync(
            int userId,
            int recommendationId,
            UpdateRecommendationDto dto,
            CancellationToken cancellationToken = default)
        {
            var officer = await GetActiveOfficerAsync(
                userId, cancellationToken);

            if (officer == null)
            {
                return new RecommendationResult(
                    RecommendationResultStatus.OfficerUnavailable);
            }

            var recommendation = await _context.Recommendations
                .FirstOrDefaultAsync(
                    r => r.RecommendationId == recommendationId &&
                         r.OfficerId == officer.OfficerId,
                    cancellationToken);

            if (recommendation == null)
            {
                return new RecommendationResult(
                    RecommendationResultStatus.NotFound);
            }

            // Archived records cannot be edited or republished.
            if (recommendation.Status == "Archived")
            {
                return new RecommendationResult(
                    RecommendationResultStatus.Archived);
            }

            string title = dto.Title?.Trim() ?? string.Empty;
            string description = dto.Description?.Trim()
                ?? string.Empty;
            string? category = NormalizeOptional(dto.Category);

            string? validationError = ValidateContent(
                title, description, category);

            if (validationError != null)
            {
                return Invalid(validationError);
            }

            if (dto.Status != "Draft" &&
                dto.Status != "Published" &&
                dto.Status != "Archived")
            {
                return Invalid(
                    "Status must be Draft, Published or Archived.");
            }

            recommendation.Title = title;
            recommendation.Description = description;
            recommendation.Category = category;
            recommendation.Status = dto.Status;
            recommendation.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return new RecommendationResult(
                RecommendationResultStatus.Success,
                Recommendation: ToDto(recommendation));
        }

        // Soft delete by setting the status to Archived.
        public async Task<RecommendationResult> ArchiveAsync(
            int userId,
            int recommendationId,
            CancellationToken cancellationToken = default)
        {
            var officer = await GetActiveOfficerAsync(
                userId, cancellationToken);

            if (officer == null)
            {
                return new RecommendationResult(
                    RecommendationResultStatus.OfficerUnavailable);
            }

            var recommendation = await _context.Recommendations
                .FirstOrDefaultAsync(
                    r => r.RecommendationId == recommendationId &&
                         r.OfficerId == officer.OfficerId,
                    cancellationToken);

            if (recommendation == null)
            {
                return new RecommendationResult(
                    RecommendationResultStatus.NotFound);
            }

            if (recommendation.Status == "Archived")
            {
                return new RecommendationResult(
                    RecommendationResultStatus.AlreadyArchived);
            }

            recommendation.Status = "Archived";
            recommendation.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return new RecommendationResult(
                RecommendationResultStatus.Success);
        }

        // Find the active officer linked to the authenticated UserId.
        private async Task<AgricultureOfficer?> GetActiveOfficerAsync(
            int userId,
            CancellationToken cancellationToken)
        {
            return await _context.AgricultureOfficers
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    o => o.UserId == userId && o.IsActive,
                    cancellationToken);
        }

        // Validate normalized recommendation content.
        private static string? ValidateContent(
            string title,
            string description,
            string? category)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description))
            {
                return "Title and description are required.";
            }

            if (title.Length > 150)
            {
                return "Title cannot exceed 150 characters.";
            }

            if (category != null && category.Length > 50)
            {
                return "Category cannot exceed 50 characters.";
            }

            return null;
        }

        // Create an invalid-input service result.
        private static RecommendationResult Invalid(string message)
        {
            return new RecommendationResult(
                RecommendationResultStatus.InvalidInput,
                Error: message);
        }

        // Normalize optional text values.
        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        // Project database queries directly into response DTOs.
        private static IQueryable<RecommendationResponseDto>
            ProjectToDto(IQueryable<Recommendation> query)
        {
            return query.Select(r => new RecommendationResponseDto
            {
                RecommendationId = r.RecommendationId,
                OfficerId = r.OfficerId,
                Title = r.Title,
                Description = r.Description,
                Category = r.Category,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            });
        }

        // Convert one entity into a response DTO.
        private static RecommendationResponseDto ToDto(
            Recommendation recommendation)
        {
            return new RecommendationResponseDto
            {
                RecommendationId = recommendation.RecommendationId,
                OfficerId = recommendation.OfficerId,
                Title = recommendation.Title,
                Description = recommendation.Description,
                Category = recommendation.Category,
                Status = recommendation.Status,
                CreatedAt = recommendation.CreatedAt,
                UpdatedAt = recommendation.UpdatedAt
            };
        }
    }
}
