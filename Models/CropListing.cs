using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.Models;

public class CropListing
{
    // Primary key of the crop listing.
    [Key]
    public int Id { get; set; }

    // ID of the farmer who created the crop listing.
    [Required]
    public int FarmerId { get; set; }

    // Name of the crop being listed.
    [Required]
    [StringLength(120)]
    public string CropName { get; set; } = string.Empty;

    // Available quantity of the crop.
    [Required]
    [Range(0.01, 100000000)]
    public decimal Quantity { get; set; }

    // Measurement unit of the crop (e.g., kg, tons).
    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    // Selling price per unit of the crop.
    [Required]
    [Range(0.01, 100000000)]
    public decimal PricePerUnit { get; set; }

    // Location where the crop is available.
    [Required]
    [StringLength(300)]
    public string Location { get; set; } = string.Empty;

    // Optional additional information about the crop.
    [StringLength(1000)]
    public string? Description { get; set; }

    // Current status of the crop listing. Defaults to Available.
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Available";

    // Date and time when the crop listing was created (UTC).
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Date and time when the crop listing was last updated (UTC).
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation property connecting the listing to its farmer.
    [Required]
    public Farmer Farmer { get; set; } = null!;

}