using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriConnectApi.DTOs.Auth;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<RegisteredResponseDto>> Register(
        [FromBody] RegisterFarmerDto registerDto,
        CancellationToken ct)
    {
        var result = await _authService.FarmerRegister(registerDto, ct);

        if (result == null)
        {
            return BadRequest(new
            {
                message = "Registration failed. Email may have already been registered."
            });
        }

        return Ok(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginDto loginDto,
        CancellationToken ct)
    {
        var result = await _authService.LoginFarmerAsync(loginDto, ct);

        if (result == null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        return Ok(result);
    }
}
