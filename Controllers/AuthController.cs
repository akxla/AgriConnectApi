using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriConnectApi.DTOs;
using AuthDtos = AgriConnectApi.DTOs.Auth;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto registerDto)
    {
        var result = await _authService.RegisterAsync(registerDto);

        if (result == null)
        {
            return BadRequest(new { message = "Registration failed. Email may have already Registered." });
        }

        return Ok(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);

        if (result == null)
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(result);
    }

    [HttpGet("user/{userId}")]
    [Authorize]
    public async Task<ActionResult<UserResponseDto>> GetUserById(int userId)
    {
        var result = await _authService.GetUserByIdAsync(userId);

        if (result == null)
            return NotFound(new { message = "User not found." });

        return Ok(result);
    }

    [HttpPost("farmer/register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthDtos.RegisteredResponseDto>> FarmerRegister(
        [FromBody] AuthDtos.RegisterFarmerDto registerDto,
        CancellationToken ct)
    {
        try
        {
            var result = await _authService.FarmerRegisterAsync(registerDto, ct);

            if (result == null)
            {
                return BadRequest(new
                {
                    message = "Registration failed. Email may have already been registered."
                });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("farmer/login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthDtos.LoginResponseDto>> FarmerLogin(
        [FromBody] AuthDtos.LoginDto loginDto,
        CancellationToken ct)
    {
        try
        {
            var result = await _authService.FarmerLoginAsync(loginDto, ct);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new
            {
                message = ex.Message
            });
        }
    }
}