using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);
    Task<UserResponseDto?> GetUserByIdAsync(int userId);
}