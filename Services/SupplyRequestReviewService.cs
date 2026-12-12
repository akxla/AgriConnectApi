
using AgriConnectApi.DTOs.SupplyRequestReview;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Services
{
    public class SupplyRequestReviewService
        : ISupplyRequestReviewService
    {
        public string? ValidateReviewDecision(
            ReviewSupplyRequestDto dto)
        {
            // Step 1: Verify that review details were provided.
            if (dto == null)
            {
                return "Review details are required.";
            }

            // Step 2: Validate the review decision.
            if (dto.Decision != "Approved" &&
                dto.Decision != "Rejected")
            {
                return "Decision must be Approved or Rejected.";
            }

            // Step 3: Normalize remarks for validation.
            string? remarks = dto.Remarks?.Trim();

            // Step 4: Check the maximum allowed remarks length.
            if (remarks != null && remarks.Length > 500)
            {
                return "Review remarks cannot exceed 500 characters.";
            }

            // Step 5: Require an explanation for rejected requests.
            if (dto.Decision == "Rejected" &&
                string.IsNullOrWhiteSpace(remarks))
            {
                return "A rejection reason is required.";
            }

            // Step 6: Validation successful.
            return null;
        }
    }
}
