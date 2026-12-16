using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.Models;

public class SupplyRequest
{
    // Primary key of the supply request.
    [Key]
    public int Id { get; set; }

    // ID of the farmer who submitted the supply request.
    [Required]
    public int FarmerId { get; set; }

    // Name of the agricultural item requested.
    [Required]
    [StringLength(120)]
    public string ItemName { get; set; } = string.Empty;

    // Required quantity of the requested item.
    [Required]
    [Range(0.01, 100000000)]
    public decimal Quantity { get; set; }

    // Measurement unit of the requested item (e.g., kg, liters).
    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    // Location where the requested items should be delivered.
    [Required]
    [StringLength(300)]
    public string DeliveryLocation { get; set; } = string.Empty;

    // Preferred date for receiving the requested items.
    [Required]
    public DateOnly PreferredDate { get; set; }

    // Current status of the supply request. Defaults to Pending.
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Pending";

    // Date and time when the supply request was created (UTC).
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Date and time when the supply request was last updated (UTC).
    public DateTime? UpdatedAtUtc { get; set; }

    public int? ReviewedByOfficerId { get; set; }

    [StringLength(500)]
    public string? ReviewRemarks { get; set; }

    public DateTime? ReviewedAt { get; set; }

    // Navigation property connecting the request to its farmer.
    [Required]
    public Farmer Farmer { get; set; } = null!;

    // Collection of orders associated with this supply request.
    public ICollection<Order> Orders { get; set; } = new List<Order>();

}