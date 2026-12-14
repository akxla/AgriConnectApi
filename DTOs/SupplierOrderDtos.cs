namespace AgriConnectApi.DTOs;

// Only if Farmer Status = Confirmed
// Assumes: delivery will be delivered exactly to the location metioned in the supply request. 
public class SupplierOrderResponseDto
{
    public int OrderId { get; set; }
    public int FarmerId { get; set; }
    public int SupplyRequestId { get; set; }
    public int QuotationId { get; set; }

    //Order Related Details from quotation
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal OrderedQuantity { get; set; }
    public decimal PricePerUnit { get; set; }
    public DateTime EstimatedDate { get; set; }

    // From supply request
    public string DeliveryLocation { get; set; } = string.Empty;

    //Specific
    public string OrderStatus { get; set; } = string.Empty;
    public DateTime ConfirmedAtUtc { get; set; }
}
