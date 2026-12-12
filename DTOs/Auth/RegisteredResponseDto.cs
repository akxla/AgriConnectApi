namespace AgriConnectApi.DTOs.Auth;

public class RegisteredResponseDto
{
    public int UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Role { get; set; } = "Farmer";
    
    public string PhoneNumber { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string District { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }

}