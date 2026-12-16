namespace AgriConnectApi.DTOs;

// only Status = "Available";
public class CropMarketResponseDto
{
    
    public int CropListId { get; set; }

    public int FarmerId { get; set; }

    public string FarmerPhoneNumber { get; set; } = string.Empty;
    
    public string CropName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public string Unit { get; set; } = string.Empty;

    public decimal PricePerUnit { get; set; }

    public string Location { get; set; } = string.Empty;

    public string? Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

}

