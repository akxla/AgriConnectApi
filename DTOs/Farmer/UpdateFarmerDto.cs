using System.ComponentModel.DataAnnotations;
namespace AgriConnectApi.DTOs.Farmer;
public class UpdateFarmerDto
{
    [Required]
    [StringLength(120, MinimumLength = 2)] 
    public string FullName { get; set; } = "";

    [Required] 
    [StringLength(30)] 
    public string PhoneNumber { get; set; } = "";

    [Required]
    [StringLength(300)] 
    public string Address { get; set; } = "";

    [Required] 
    [StringLength(100)] 
    public string District { get; set; } = "";

}
