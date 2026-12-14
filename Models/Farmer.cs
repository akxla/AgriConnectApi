using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.Models;

public class Farmer
{
    // Primary key of the farmer.
    [Key]
    public int Id { get; set; }

    // Full name of the farmer.
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    // Email address used for communication and login.
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    // Securely hashed password of the farmer.
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    // Contact number of the farmer.
    [Required]
    [Phone]
    [StringLength(15)]
    public string PhoneNumber { get; set; } = string.Empty;

    // Residential address of the farmer.
    [Required]
    public string Address { get; set; } = string.Empty;

    // District where the farmer is located.
    [Required]
    public string District { get; set; } = string.Empty;

    // Indicates whether the farmer account is active.
    public bool IsActive { get; set; } = true;

    // Date and time when the farmer account was created (UTC).
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Date and time of the farmer's most recent update (UTC).
    public DateTime? UpdatedAtUtc { get; set; }

    // Collection of supply requests submitted by the farmer.
    public ICollection<SupplyRequest> SupplyRequests { get; set; } = new List<SupplyRequest>();

    // Collection of crop listings created by the farmer.
    public ICollection<CropListing> CropListings { get; set; } = new List<CropListing>();

    // Collection of orders associated with the farmer.
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}