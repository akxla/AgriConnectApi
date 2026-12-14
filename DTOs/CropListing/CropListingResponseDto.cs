namespace AgriConnectApi.DTOs.CropListing;

public class CropListingResponseDto
{

    public int Id { get; set; }

    public int FarmerId { get; set; }

    public string FarmerName { get; set; } = string.Empty;

    public string CropName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    // Measurement unit of the crop (e.g., kg, tons).
    public string Unit { get; set; } = string.Empty;

    public decimal PricePerUnit { get; set; }

    public string Location { get; set; } = string.Empty;

    // Optional additional information about the crop.
    public string? Description { get; set; }

    // Current status of the crop listing (e.g., Available, Sold).
    public string Status { get; set; } = string.Empty;

    // Date and time when the crop listing was created
    public DateTime CreatedAtUtc { get; set; }
    
}