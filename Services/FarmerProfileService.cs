using AgriConnectApi.Data;
using AgriConnectApi.DTOs.Farmer;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services;

public class FarmerProfileService : IFarmerService
{
    private readonly FarmerDbContext _db;

    public FarmerProfileService(FarmerDbContext db)
    {
        _db = db;
    }

    public async Task<FarmerResponseDto?> GetAsync(int id, CancellationToken ct)
    {
        var farmer = await _db.Farmers
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.IsActive, ct);

        return farmer is null ? null : Map(farmer);
    }

    public async Task<FarmerResponseDto?> UpdateAsync(int id, UpdateFarmerDto dto, CancellationToken ct)
    {
        var farmer = await _db.Farmers
            .SingleOrDefaultAsync(x => x.Id == id && x.IsActive, ct);

        if (farmer is null)
        {
            return null;
        }

        farmer.FullName = dto.FullName.Trim();
        farmer.PhoneNumber = dto.PhoneNumber.Trim();
        farmer.Address = dto.Address.Trim();
        farmer.District = dto.District.Trim();
        farmer.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return Map(farmer);
    }

    private static FarmerResponseDto Map(Farmer f)
    {
        return new FarmerResponseDto
        {
            Id = f.Id,
            FullName = f.FullName,
            Email = f.Email,
            PhoneNumber = f.PhoneNumber,
            Address = f.Address,
            District = f.District,
            CreatedAtUtc = f.CreatedAtUtc
        };
    }
}