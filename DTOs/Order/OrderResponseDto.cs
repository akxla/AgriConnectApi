namespace AgriConnectApi.DTOs.Order;

public class OrderResponseDto
{
    public int Id { get; set; }

    public int SupplyRequestId { get; set; }

    // Reference number of the supplier's quotation.
    public string QuotationId { get; set; } = string.Empty;

    public decimal AgreedAmount { get; set; }

    // Status of the order 
    public string Status { get; set; } = string.Empty;

    public DateTime ConfirmedAtUtc { get; set; }

}