using System.ComponentModel.DataAnnotations;

namespace FarmerService.Models;
public class Farmer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set ;} = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set ;} = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;
 
    [Required]
    [Phone]
    [MaxLength(15)]
    public string Phone { get; set; } = string.Empty;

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





    