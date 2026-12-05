
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using AgriConnectApi.DTOs.Recommendation;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/recommendations")]
    public class RecommendationsController : ControllerBase
    {
        private readonly IRecommendationService _recommendationService;

        public RecommendationsController(
            IRecommendationService recommendationService)
        {
            _recommendationService = recommendationService;
        }

        // GET: api/recommendations
        // Public users can view published recommendations.
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var recommendations =
                await _recommendationService.GetPublishedAsync(
                    cancellationToken);

            return Ok(recommendations);
        }

        // GET: api/recommendations/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var recommendation =
                await _recommendationService.GetPublishedByIdAsync(
                    id,
                    cancellationToken);

            if (recommendation == null)
            {
                return NotFound(new
                {
                    message = "Published recommendation not found."
                });
            }

            return Ok(recommendation);
        }

        // GET: api/recommendations/mine
        [HttpGet("mine")]
        [Authorize(Roles = "Agricultural_Officer")]
        public async Task<IActionResult> GetMine(
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (userId == null)
            {
                return Forbid();
            }

            var result = await _recommendationService.GetMineAsync(
                userId.Value,
                cancellationToken);

            if (result.Status ==
                RecommendationResultStatus.OfficerUnavailable)
            {
                return Forbid();
            }

            if (result.Status != RecommendationResultStatus.Success)
            {
                return StatusCode(500, new
                {
                    message = "Unexpected recommendation result."
                });
            }

            return Ok(result.Recommendations);
        }

        // POST: api/recommendations
        [HttpPost]
        [Authorize(Roles = "Agricultural_Officer")]
        public async Task<IActionResult> Create(
            [FromBody] CreateRecommendationDto dto,
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (userId == null)
            {
                return Forbid();
            }

            var result = await _recommendationService.CreateAsync(
                userId.Value,
                dto,
                cancellationToken);

            if (result.Status ==
                RecommendationResultStatus.OfficerUnavailable)
            {
                return Forbid();
            }

            if (result.Status ==
                RecommendationResultStatus.InvalidInput)
            {
                return BadRequest(new
                {
                    message = result.Error
                });
            }

            if (result.Status != RecommendationResultStatus.Success ||
                result.Recommendation == null)
            {
                return StatusCode(500, new
                {
                    message = "Unexpected recommendation result."
                });
            }

            return Created(
                $"/api/recommendations/{result.Recommendation.RecommendationId}",
                new
                {
                    message = "Recommendation created successfully.",
                    recommendation = result.Recommendation
                });
        }

        // PUT: api/recommendations/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Agricultural_Officer")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateRecommendationDto dto,
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (userId == null)
            {
                return Forbid();
            }

            var result = await _recommendationService.UpdateAsync(
                userId.Value,
                id,
                dto,
                cancellationToken);

            switch (result.Status)
            {
                case RecommendationResultStatus.OfficerUnavailable:
                    return Forbid();

                case RecommendationResultStatus.NotFound:
                    return NotFound(new
                    {
                        message = "Your recommendation was not found."
                    });

                case RecommendationResultStatus.Archived:
                    return Conflict(new
                    {
                        message = "Archived recommendations cannot be updated."
                    });

                case RecommendationResultStatus.InvalidInput:
                    return BadRequest(new
                    {
                        message = result.Error
                    });

                case RecommendationResultStatus.Success:
                    if (result.Recommendation == null)
                    {
                        break;
                    }

                    return Ok(new
                    {
                        message = "Recommendation updated successfully.",
                        recommendation = result.Recommendation
                    });
            }

            return StatusCode(500, new
            {
                message = "Unexpected recommendation result."
            });
        }

        // DELETE: api/recommendations/5
        // Soft delete: mark the recommendation as Archived.
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Agricultural_Officer")]
        public async Task<IActionResult> Archive(
            int id,
            CancellationToken cancellationToken)
        {
            int? userId = GetCurrentUserId();

            if (userId == null)
            {
                return Forbid();
            }

            var result = await _recommendationService.ArchiveAsync(
                userId.Value,
                id,
                cancellationToken);

            switch (result.Status)
            {
                case RecommendationResultStatus.OfficerUnavailable:
                    return Forbid();

                case RecommendationResultStatus.NotFound:
                    return NotFound(new
                    {
                        message = "Your recommendation was not found."
                    });

                case RecommendationResultStatus.AlreadyArchived:
                    return BadRequest(new
                    {
                        message = "Recommendation is already archived."
                    });

                case RecommendationResultStatus.Success:
                    return Ok(new
                    {
                        message = "Recommendation archived successfully."
                    });
            }

            return StatusCode(500, new
            {
                message = "Unexpected recommendation result."
            });
        }

        // Read UserId from the authenticated JWT principal.
        private int? GetCurrentUserId()
        {
            string? claimValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(claimValue, out int userId)
                ? userId
                : null;
        }
    }
}

