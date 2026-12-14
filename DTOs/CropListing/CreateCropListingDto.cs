using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.DTOs.CropListing;

public class CreateCropListingDto
{
    [Required]
    [StringLength(120)]
    public string CropName { get; set; } = string.Empty;

    //[Range(0.01, 100000000)]
    public decimal Quantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(0.01, 100000000)]
    public decimal PricePerUnit { get; set; }

    [Required]
    [StringLength(300)]
    public string Location { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

}