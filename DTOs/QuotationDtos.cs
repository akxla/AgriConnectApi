namespace AgriConnectApi.DTOs;

//To Browse Supply Requests

// only for Status = "Pending";
public class SupplyRequestResponseDto
{
    public int SupplyRequestID {get; set;}
    public string ItemName {get; set;} = string.Empty;
    public string Unit {get; set;} = string.Empty; //kg, L, Bag, Box, etc.
    public decimal RequestedQuantity {get; set;}
    //public string Category {get; set;} = ""; //Supplies, Tools, Fertilizers, Seeds, Pesticides, Equipment, etc.
    public DateOnly PreferredDate { get; set; }
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime CreatedAt {get; set;}
}

public class MakeAQuoteToARequestDto
{
    public decimal PricePerUnit { get; set; }
    public decimal StockQuantity { get; set; }
    public DateTime EstimatedDate { get; set; }
}

public class QuotationResponseDto
{
    public int QuotationID { get; set; }
    public int RequestID { get; set; }
    public int SupplierID { get; set; }
    public int ProductID { get; set; }
    public decimal PricePerUnit { get; set; }
    public decimal StockQuantity { get; set; }
    public DateTime EstimatedDate { get; set; }
    public DateTime CreatedAt {get; set;}
    public string VerificationStatus { get; set; } = string.Empty;
    public string OrderSelectionStatus  { get; set; } = string.Empty;

}

