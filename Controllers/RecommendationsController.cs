
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using AgriConnectApi.Data;
using AgriConnectApi.Models;
using AgriConnectApi.DTOs.Recommendation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/recommendations")]
    public class RecommendationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecommendationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/recommendations
        // Public users can view only published recommendations.
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var recommendations = await _context.Recommendations
                .AsNoTracking()
                .Where(r => r.Status == "Published")
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new RecommendationResponseDto
                {
                    RecommendationId = r.RecommendationId,
                    OfficerId = r.OfficerId,
                    Title = r.Title,
                    Description = r.Description,
                    Category = r.Category,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt
                })
                .ToListAsync();

            return Ok(recommendations);
        }

        // GET: api/recommendations/5
        // Public users can view a published recommendation by ID.
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var recommendation = await _context.Recommendations
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.RecommendationId == id &&
                    r.Status == "Published");

            if (recommendation == null)
            {
                return NotFound(new
                {
                    message = "Published recommendation not found."
                });
            }

            return Ok(ToDto(recommendation));
        }

        // GET: api/recommendations/mine
        // Officers can view their own recommendations.
        [HttpGet("mine")]
        [Authorize(Roles = "AgricultureOfficer")]
        public async Task<IActionResult> GetMine()
        {
            var officer = await GetCurrentOfficerAsync();

            if (officer == null)
            {
                return Forbid();
            }

            var recommendations = await _context.Recommendations
                .AsNoTracking()
                .Where(r => r.OfficerId == officer.OfficerId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new RecommendationResponseDto
                {
                    RecommendationId = r.RecommendationId,
                    OfficerId = r.OfficerId,
                    Title = r.Title,
                    Description = r.Description,
                    Category = r.Category,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt
                })
                .ToListAsync();

            return Ok(recommendations);
        }

        // POST: api/recommendations
        // Create a new recommendation.
        [HttpPost]
        [Authorize(Roles = "AgricultureOfficer")]
        public async Task<IActionResult> Create(
            [FromBody] CreateRecommendationDto dto)
        {
            var officer = await GetCurrentOfficerAsync();

            if (officer == null)
            {
                return Forbid();
            }

            // Normalize input before saving.
            string title = dto.Title?.Trim() ?? string.Empty;
            string description = dto.Description?.Trim() ?? string.Empty;

            // Validate required fields.
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description))
            {
                return BadRequest(new
                {
                    message = "Title and description are required."
                });
            }

            // Validate title length after trimming.
            if (title.Length > 150)
            {
                return BadRequest(new
                {
                    message = "Title cannot exceed 150 characters."
                });
            }

            var recommendation = new Recommendation
            {
                OfficerId = officer.OfficerId,
                Title = title,
                Description = description,
                Category = NormalizeOptional(dto.Category),
                Status = dto.Status,
                CreatedAt = DateTime.UtcNow
            };

            _context.Recommendations.Add(recommendation);
            await _context.SaveChangesAsync();

            return Created(
                $"/api/recommendations/{recommendation.RecommendationId}",
                new
                {
                    message = "Recommendation created successfully.",
                    recommendation = ToDto(recommendation)
                });
        }

        // PUT: api/recommendations/5
        // Update an existing recommendation owned by the officer.
        [HttpPut("{id:int}")]
        [Authorize(Roles = "AgricultureOfficer")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateRecommendationDto dto)
        {
            var officer = await GetCurrentOfficerAsync();

            if (officer == null)
            {
                return Forbid();
            }

            // Find only a recommendation owned by this officer.
            var recommendation = await _context.Recommendations
                .FirstOrDefaultAsync(r =>
                    r.RecommendationId == id &&
                    r.OfficerId == officer.OfficerId);

            if (recommendation == null)
            {
                return NotFound(new
                {
                    message = "Your recommendation was not found."
                });
            }

            // Archived recommendations cannot be edited or republished.
            if (recommendation.Status == "Archived")
            {
                return Conflict(new
                {
                    message = "Archived recommendations cannot be updated."
                });
            }

            // Normalize input before updating.
            string title = dto.Title?.Trim() ?? string.Empty;
            string description = dto.Description?.Trim() ?? string.Empty;

            // Validate required fields.
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description))
            {
                return BadRequest(new
                {
                    message = "Title and description are required."
                });
            }

            // Validate title length after trimming.
            if (title.Length > 150)
            {
                return BadRequest(new
                {
                    message = "Title cannot exceed 150 characters."
                });
            }

            recommendation.Title = title;
            recommendation.Description = description;
            recommendation.Category = NormalizeOptional(dto.Category);
            recommendation.Status = dto.Status;
            recommendation.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Recommendation updated successfully.",
                recommendation = ToDto(recommendation)
            });
        }

        // DELETE: api/recommendations/5
        // Soft delete by archiving rather than deleting the database record.
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "AgricultureOfficer")]
        public async Task<IActionResult> Archive(int id)
        {
            var officer = await GetCurrentOfficerAsync();

            if (officer == null)
            {
                return Forbid();
            }

            var recommendation = await _context.Recommendations
                .FirstOrDefaultAsync(r =>
                    r.RecommendationId == id &&
                    r.OfficerId == officer.OfficerId);

            if (recommendation == null)
            {
                return NotFound(new
                {
                    message = "Your recommendation was not found."
                });
            }

            // Prevent archiving the same recommendation twice.
            if (recommendation.Status == "Archived")
            {
                return BadRequest(new
                {
                    message = "Recommendation is already archived."
                });
            }

            recommendation.Status = "Archived";
            recommendation.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Recommendation archived successfully."
            });
        }

        // Retrieve the active officer using the authenticated UserId.
        private async Task<AgricultureOfficer?> GetCurrentOfficerAsync()
        {
            var claimValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimValue, out int userId))
            {
                return null;
            }

            return await _context.AgricultureOfficers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.UserId == userId && o.IsActive);
        }

        // Convert whitespace-only optional text to null.
        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        // Convert the database entity into a response DTO.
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
