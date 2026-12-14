using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.Models;

public class Order
{
    // Primary key of the order.
    [Key]
    public int Id { get; set; }

    // ID of the farmer who placed the order.
    [Required]
    public int FarmerId { get; set; }

    // ID of the associated supply request.
    [Required]
    public int SupplyRequestId { get; set; }

    // SupplierService owns this quotation identifier.
    // It is not a local foreign key.
    [Required]
    [StringLength(100)]
    public string QuotationId { get; set; } = string.Empty;

    // Final amount agreed upon for the order.
    [Required]
    [Range(0.01, 100000000)]
    public decimal AgreedAmount { get; set; }

    // Current order status. Defaults to Confirmed.
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Confirmed";

    // Date and time when the order was confirmed (UTC).
    [Required]
    public DateTime ConfirmedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation property connecting the order to its farmer.
    [Required]
    public Farmer Farmer { get; set; } = null!;

    // Navigation property connecting the order to its supply request.
    [Required]
    public SupplyRequest SupplyRequest { get; set; } = null!;
}