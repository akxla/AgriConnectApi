using AgriConnectApi.DTOs.Auth;

namespace AgriConnectApi.IServices;

public interface IAuthService
{
   
    Task<RegisteredResponseDto> FarmerRegister(RegisterFarmerDto dto, CancellationToken ct);

    Task<LoginResponseDto> LoginFarmerAsync(LoginDto dto, CancellationToken ct);
}