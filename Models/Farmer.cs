using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnectApi.Models;

public class Farmer
{
    // Primary key of the farmer.
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    // Full name of the farmer.
    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    // Email address used for communication and login.
    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    // Securely hashed password of the farmer.
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    
    [Required]
    [Phone]
    [StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;
  
    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    public string District { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<SupplyRequest> SupplyRequests { get; set; } = new List<SupplyRequest>();

    public ICollection<CropListing> CropListings { get; set; } = new List<CropListing>();

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}