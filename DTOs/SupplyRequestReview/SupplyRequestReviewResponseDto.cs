
using System;

namespace AgriConnectApi.DTOs.SupplyRequestReview
{
    public class SupplyRequestReviewResponseDto
    {
        public int SupplyRequestId { get; set; }

        public string ReviewStatus { get; set; }
            = string.Empty;

        public int? ReviewedByOfficerId { get; set; }

        public string? ReviewRemarks { get; set; }

        public DateTime? ReviewedAt { get; set; }
    }
}
