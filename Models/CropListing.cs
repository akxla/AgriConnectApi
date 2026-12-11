namespace FarmerService.Models;

public class CropListing
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public string CropName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal PricePerUnit { get; set; }
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "Available";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public Farmer Farmer { get; set; } = null!;

}
