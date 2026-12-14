using AgriConnectApi.DTOs;
using AuthDtos = AgriConnectApi.DTOs.Auth;

namespace AgriConnectApi.IServices;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);
    Task<UserResponseDto?> GetUserByIdAsync(int userId);

    Task<AuthDtos.RegisteredResponseDto> FarmerRegisterAsync(AuthDtos.RegisterFarmerDto dto, CancellationToken ct);
    Task<AuthDtos.LoginResponseDto> FarmerLoginAsync(AuthDtos.LoginDto dto, CancellationToken ct);
}
