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
        if (registerDto.Role != "Farmer" &&
            registerDto.Role != "Supplier" &&
            registerDto.Role != "Agricultural_Officer" &&
            registerDto.Role != "Admin")
            return null;

        if (registerDto.Role == "Farmer")
        {
            try
            {
                var fullName = $"{registerDto.FirstName} {registerDto.LastName}".Trim();
                var farmerDto = new AuthDtos.RegisterFarmerDto
                {
                    FullName = string.IsNullOrEmpty(fullName) ? registerDto.Email.Trim() : fullName,
                    Email = registerDto.Email,
                    Password = registerDto.Password,
                    Role = "Farmer",
                    PhoneNumber = registerDto.PhoneNumber,
                    Address = "Not specified",
                    District = "Not specified"
                };

                var farmerReg = await FarmerRegisterAsync(farmerDto, CancellationToken.None);
                var nameParts = farmerReg.FullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

                var farmerLogin = await FarmerLoginAsync(
                    new AuthDtos.LoginDto { Email = registerDto.Email, Password = registerDto.Password },
                    CancellationToken.None);

                return new AuthResponseDto
                {
                    Token = farmerLogin.Token,
                    ExpiresIn = _config.GetValue<int>("JwtSettings:ExpiryMinutes"),
                    FirstName = nameParts.Length > 0 ? nameParts[0] : farmerReg.FullName,
                    LastName = nameParts.Length > 1 ? nameParts[1] : "",
                    Email = farmerReg.Email,
                    Role = farmerReg.Role
                };
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
            return null;

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

        var registeringUser = new User
        {
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Email = registerDto.Email,
            PasswordHash = passwordHash,
            Role = registerDto.Role,
            PhoneNumber = registerDto.PhoneNumber
        };

        _context.Users.Add(registeringUser);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(registeringUser);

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

public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var loginUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if (loginUser != null && loginUser.Role == "Farmer")
        {
            try
            {
                var farmerLogin = await FarmerLoginAsync(
                    new AuthDtos.LoginDto { Email = loginDto.Email, Password = loginDto.Password },
                    CancellationToken.None);

                var nameParts = farmerLogin.FullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                return new AuthResponseDto
                {
                    Token = farmerLogin.Token,
                    ExpiresIn = _config.GetSection("JwtSettings").GetValue<int>("ExpiryMinutes"),
                    Email = farmerLogin.Email,
                    FirstName = nameParts.Length > 0 ? nameParts[0] : farmerLogin.FullName,
                    LastName = nameParts.Length > 1 ? nameParts[1] : "",
                    Role = farmerLogin.Role
                };
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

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
        if (await _context.Farmers.AnyAsync(x => x.Email == email, ct) ||
            await _context.Users.AnyAsync(u => u.Email.ToLower() == email, ct))
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var parts = dto.FullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var firstName = parts.Length > 0 ? parts[0] : dto.FullName.Trim();
        var lastName = parts.Length > 1 ? parts[1] : "";

        var tempFarmer = new Farmer();
        var hashedPassword = _hasher.HashPassword(tempFarmer, dto.Password);

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PasswordHash = hashedPassword,
            Role = "Farmer",
            PhoneNumber = dto.PhoneNumber.Trim()
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        var farmer = new Farmer
        {
            UserId = user.UserId,
            FullName = dto.FullName.Trim(),
            Email = email,
            PhoneNumber = dto.PhoneNumber.Trim(),
            Address = dto.Address.Trim(),
            District = dto.District.Trim(),
            PasswordHash = hashedPassword,
            IsActive = true
        };

        _context.Farmers.Add(farmer);
        await _context.SaveChangesAsync(ct);

        return new AuthDtos.RegisteredResponseDto
        {
            UserId = user.UserId,
            FullName = farmer.FullName,
            Email = farmer.Email,
            Role = "Farmer",
            PhoneNumber = farmer.PhoneNumber,
            Address = farmer.Address,
            District = farmer.District,
            CreatedAt = farmer.CreatedAtUtc
        };
    }

    public async Task<AuthDtos.LoginResponseDto> FarmerLoginAsync(AuthDtos.LoginDto dto,CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var farmer = await _context.Farmers.SingleOrDefaultAsync(x => x.Email == email && x.IsActive, ct);

        if (farmer is null ||
            _hasher.VerifyHashedPassword(farmer, farmer.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return await BuildFarmerLoginResponseAsync(farmer, ct);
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

    //farmer stuff

    private async Task<AuthDtos.LoginResponseDto> BuildFarmerLoginResponseAsync(Farmer farmer,CancellationToken ct = default)
    {
        if (farmer.UserId == 0)
        {
            var email = farmer.Email.Trim().ToLowerInvariant();
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email, ct);
            if (existingUser == null)
            {
                var parts = farmer.FullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                existingUser = new User
                {
                    FirstName = parts.Length > 0 ? parts[0] : farmer.FullName,
                    LastName = parts.Length > 1 ? parts[1] : "",
                    Email = farmer.Email,
                    PasswordHash = farmer.PasswordHash,
                    Role = "Farmer",
                    PhoneNumber = farmer.PhoneNumber
                };
                _context.Users.Add(existingUser);
                await _context.SaveChangesAsync(ct);
            }

            farmer.UserId = existingUser.UserId;
            await _context.SaveChangesAsync(ct);
        }

        var jwtSettings = _config.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey is missing.");
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expiryMinutes = jwtSettings.GetValue<int?>("ExpiryMinutes") ?? 60;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, farmer.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, farmer.UserId.ToString()),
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
            UserId = farmer.UserId,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresIn = expiryMinutes * 60,
            Email = farmer.Email,
            FullName = farmer.FullName,
            Role = "Farmer"
        };
    }
}