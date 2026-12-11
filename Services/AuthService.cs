using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System.Text;

using AgriConnectApi.Data;
using AgriConnectApi.DTOs; 
using AgriConnectApi.IServices;
using AgriConnectApi.Models;

namespace AgriConnectApi.Services;

public class AuthService : IAuthServices
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _config = configuration;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
    {
        if (registerDto.Role != "Farmer" && registerDto.Role != "Supplier" && registerDto.Role != "Agricultural_Officer" && registerDto.Role != "Admin")
            return null;
        
        if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
            return null;
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

        var RegisteringUser = new User
        {
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Email = registerDto.Email,
            PasswordHash = passwordHash,
            Role = registerDto.Role,
            PhoneNumber = registerDto.PhoneNumber
        };

        _context.Users.Add(RegisteringUser);
        await _context.SaveChangesAsync();  

        var token = GenerateJwtToken(RegisteringUser);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresIn = _config.GetValue<int>("JwtSettings:ExpiryMinutes"),
            FirstName = RegisteringUser.FirstName,
            LastName = RegisteringUser.LastName,
            Email = RegisteringUser.Email,
            Role = RegisteringUser.Role
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var Loginuser = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
        
        if (Loginuser == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, Loginuser.PasswordHash))
            return null;
        
        var token = GenerateJwtToken(Loginuser);

        return new AuthResponseDto{
            Token = token,
            ExpiresIn = _config.GetSection("JwtSettings").GetValue<int>("ExpiryMinutes"),
            Email = Loginuser.Email,
            FirstName = Loginuser.FirstName,
            LastName = Loginuser.LastName,
            Role = Loginuser.Role
        };
    }
    
    public async Task<UserResponseDto?> GetUserByIdAsync(int userId)
    {
                var user = await _context.Users.FindAsync(userId);

        if (user == null)
            return null;

        return new UserResponseDto
        {
            UserId = user.UserId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _config.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expiryMinutes = jwtSettings.GetValue<int>("ExpiryMinutes");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}