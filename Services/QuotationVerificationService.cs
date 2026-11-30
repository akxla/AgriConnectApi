
using AgriConnectApi.DTOs.QuotationVerification;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Services
{
    public class QuotationVerificationService
        : IQuotationVerificationService
    {
        public string? ValidateDecision(VerifyQuotationDto dto)
        {
            // Step 1: Verify that the request exists.
            if (dto == null)
            {
                return "Verification details are required.";
            }

            // Step 2: Validate the verification decision.
            if (dto.Decision != "Approved" &&
                dto.Decision != "Rejected")
            {
                return "Decision must be Approved or Rejected.";
            }

            // Step 3: Normalize verification remarks.
            string? remarks = dto.Remarks?.Trim();

            // Step 4: Check maximum remarks length.
            if (remarks != null && remarks.Length > 500)
            {
                return "Remarks cannot exceed 500 characters.";
            }

            // Step 5: Require a reason when rejecting.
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
