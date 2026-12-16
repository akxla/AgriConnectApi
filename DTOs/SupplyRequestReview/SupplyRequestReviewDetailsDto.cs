namespace AgriConnectApi.DTOs.SupplyRequestReview;

public class SupplyRequestReviewDetailsDto
{
    public int SupplyRequestId { get; set; }
    public int FarmerId { get; set; }
    public string RequestStatus { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateOnly PreferredDate { get; set; }
    public DateTime RequestedAt { get; set; }
}
