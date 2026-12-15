using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgriConnectApi.Data;
using AgriConnectApi.DTOs.Auth;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AgriConnectApi.Services;

public class AuthService : IAuthService
{
    private readonly FarmerDbContext _db;
    private readonly IConfiguration _config;
    private readonly IPasswordHasher<Farmer> _hasher;

    public AuthService(FarmerDbContext db, IConfiguration config, IPasswordHasher<Farmer> hasher)
    {
        _db = db;
        _config = config;
        _hasher = hasher;
    }

    public async Task<RegisteredResponseDto> FarmerRegister(RegisterFarmerDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _db.Farmers.AnyAsync(x => x.Email == email, ct))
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

        _db.Farmers.Add(farmer);
        await _db.SaveChangesAsync(ct);

        return new RegisteredResponseDto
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

    public async Task<LoginResponseDto> LoginFarmerAsync(LoginDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var farmer = await _db.Farmers.SingleOrDefaultAsync(x => x.Email == email && x.IsActive, ct);

        if (farmer is null || _hasher.VerifyHashedPassword(farmer, farmer.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var section = _config.GetSection("Jwt");
        var expiresMinutes = int.TryParse(section["ExpiryMinutes"], out var m) ? m : 60;
        var expiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);
        var jwtKey = section["Key"] ?? section["SigningKey"]
            ?? throw new InvalidOperationException("JWT Key is missing.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, farmer.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, farmer.Email),
            new Claim(ClaimTypes.Name, farmer.FullName),
            new Claim(ClaimTypes.Role, "Farmer")
        };

        var token = new JwtSecurityToken(
            issuer: section["Issuer"],
            audience: section["Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new LoginResponseDto
        {
            UserId = farmer.Id,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresIn = expiresMinutes * 60,
            Email = farmer.Email,
            FullName = farmer.FullName,
            Role = "Farmer"
        };
    }
}