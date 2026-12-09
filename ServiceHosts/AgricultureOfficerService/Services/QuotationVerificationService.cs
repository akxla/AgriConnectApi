
using AgriConnectApi.DTOs.QuotationVerification;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Services
{
    public class QuotationVerificationService
        : IQuotationVerificationService
    {
        private const int MaxRemarksLength = 500;

        public string? ValidateDecision(VerifyQuotationDto dto)
        {
            // Ensure verification details are provided.
            if (dto == null)
            {
                return "Verification details are required.";
            }

            // Only supported decisions are accepted.
            if (dto.Decision != "Approved" &&
                dto.Decision != "Rejected")
            {
                return "Decision must be Approved or Rejected.";
            }

            // Normalize remarks before further processing.
            dto.Remarks = string.IsNullOrWhiteSpace(dto.Remarks)
                ? null
                : dto.Remarks.Trim();

            // Prevent excessively long remarks.
            if (dto.Remarks != null &&
                dto.Remarks.Length > MaxRemarksLength)
            {
                return $"Remarks cannot exceed {MaxRemarksLength} characters.";
            }

            // Rejected quotations must include a reason.
            if (dto.Decision == "Rejected" &&
                string.IsNullOrWhiteSpace(dto.Remarks))
            {
                return "A rejection reason is required.";
            }

            return null;
        }
    }
}
