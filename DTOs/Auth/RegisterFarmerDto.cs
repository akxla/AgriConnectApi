using System.ComponentModel.DataAnnotations;
namespace AgriConnectApi.DTOs.Auth;

public class RegisterFarmerDto
{
    [Required] 
    [StringLength(120)] 
    public string FullName { get; set; } = string.Empty;

    [Required] 
    [EmailAddress]
    [ StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [StringLength(30)]
    public string Role { get; set; } = "Farmer";

    [Required]
    [StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string District { get; set; } = string.Empty;

}