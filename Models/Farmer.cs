using System.ComponentModel.DataAnnotations;

namespace FarmerService.Models;
public class Farmer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set ;} = "";

    public string Email { get; set ;} = "";

    public string PasswordHash { get; set; } = "";
    
    public string Phone { get; set; } = "";

    public string Address { get; set; } = "";

    public string District { get; set; } = "";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAtUtc { get; set; }


}


    