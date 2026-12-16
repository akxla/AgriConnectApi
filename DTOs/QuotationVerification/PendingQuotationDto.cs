namespace AgriConnectApi.DTOs.QuotationVerification;

public class PendingQuotationDto
{
    public int QuotationId { get; set; }

    public int RequestId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string RequestedItem { get; set; } = string.Empty;

    public decimal PricePerUnit { get; set; }

    public decimal StockQuantity { get; set; }

    public DateTime EstimatedDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public string VerificationStatus { get; set; } = "Pending";
}