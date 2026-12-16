using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgriConnectApi.Data;
using AgriConnectApi.DTOs;
using AuthDtos = AgriConnectApi.DTOs.Auth;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AgriConnectApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;
    private readonly IPasswordHasher<Farmer> _hasher;

    public AuthService(
        AppDbContext context,
        IConfiguration configuration,
        IPasswordHasher<Farmer> hasher)
    {
        _context = context;
        _config = configuration;
        _hasher = hasher;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
    {
        var role = registerDto.Role.Trim();

        // Admin and Officer accounts must be created through
        // the authorized Admin registration endpoint.
        if (role != "Farmer" && role != "Supplier")
            return null;

        var email = registerDto.Email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == email))
            return null;

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var registeringUser = new User
            {
                FirstName = registerDto.FirstName.Trim(),
                LastName = registerDto.LastName.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                Role = role,
                PhoneNumber = registerDto.PhoneNumber.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(registeringUser);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(registeringUser);

            await transaction.CommitAsync();

            return new AuthResponseDto
            {
                Token = token,
                ExpiresIn = _config.GetValue<int>("JwtSettings:ExpiryMinutes"),
                FirstName = registeringUser.FirstName,
                LastName = registeringUser.LastName,
                Email = registeringUser.Email,
                Role = registeringUser.Role
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var loginUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if (loginUser == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, loginUser.PasswordHash))
            return null;

        var token = GenerateJwtToken(loginUser);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresIn = _config.GetSection("JwtSettings").GetValue<int>("ExpiryMinutes"),
            Email = loginUser.Email,
            FirstName = loginUser.FirstName,
            LastName = loginUser.LastName,
            Role = loginUser.Role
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

    public async Task<AuthDtos.RegisteredResponseDto> FarmerRegisterAsync(
        AuthDtos.RegisterFarmerDto dto,
        CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _context.Farmers.AnyAsync(x => x.Email == email, ct))
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var farmer = new Farmer
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PhoneNumber = dto.PhoneNumber.Trim(),
            Address = dto.Address.Trim(),
            District = dto.District.Trim()
        };

        farmer.PasswordHash = _hasher.HashPassword(farmer, dto.Password);

        _context.Farmers.Add(farmer);
        await _context.SaveChangesAsync(ct);

        return new AuthDtos.RegisteredResponseDto
        {
            UserId = farmer.Id,
            FullName = farmer.FullName,
            Email = farmer.Email,
            Role = "Farmer",
            PhoneNumber = farmer.PhoneNumber,
            Address = farmer.Address,
            District = farmer.District,
            CreatedAt = farmer.CreatedAtUtc
        };
    }

    public async Task<AuthDtos.LoginResponseDto> FarmerLoginAsync(
        AuthDtos.LoginDto dto,
        CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var farmer = await _context.Farmers.SingleOrDefaultAsync(x => x.Email == email && x.IsActive, ct);

        if (farmer is null ||
            _hasher.VerifyHashedPassword(farmer, farmer.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var jwtSettings = _config.GetSection("JwtSettings");
        var jwtFallback = _config.GetSection("Jwt");

        var secretKey = jwtSettings["SecretKey"]
            ?? jwtFallback["Key"]
            ?? jwtFallback["SigningKey"]
            ?? throw new InvalidOperationException("JWT SecretKey is missing.");

        var issuer = jwtSettings["Issuer"] ?? jwtFallback["Issuer"];
        var audience = jwtSettings["Audience"] ?? jwtFallback["Audience"];
        var expiryMinutes = jwtSettings.GetValue<int?>("ExpiryMinutes")
            ?? jwtFallback.GetValue<int?>("ExpiryMinutes")
            ?? 60;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, farmer.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, farmer.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, farmer.Email),
            new Claim(ClaimTypes.Name, farmer.FullName),
            new Claim(ClaimTypes.Role, "Farmer")
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new AuthDtos.LoginResponseDto
        {
            UserId = farmer.Id,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresIn = expiryMinutes * 60,
            Email = farmer.Email,
            FullName = farmer.FullName,
            Role = "Farmer"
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
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
