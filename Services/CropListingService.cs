using AgriConnectApi.Data;
using AgriConnectApi.DTOs.CropListing;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services;

public class CropListingService : ICropListingService
{
    private readonly FarmerDbContext _db;

    public CropListingService(FarmerDbContext db)
    {
        _db = db;
    }

    public async Task<CropListingResponseDto> CreateAsync(int farmerId, CreateCropListingDto dto, CancellationToken ct)
    {
        var listing = new CropListing
        {
            FarmerId = farmerId,
            CropName = dto.CropName.Trim(),
            Quantity = dto.Quantity,
            Unit = dto.Unit.Trim(),
            PricePerUnit = dto.PricePerUnit,
            Location = dto.Location.Trim(),
            Description = dto.Description?.Trim()
        };

        _db.CropListings.Add(listing);
        await _db.SaveChangesAsync(ct);

        return await MapAsync(listing.Id, ct);
    }

    public async Task<IReadOnlyList<CropListingResponseDto>> BrowseAsync(CancellationToken ct)
    {
        return await _db.CropListings
            .AsNoTracking()
            .Where(x => x.Status == "Available")
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new CropListingResponseDto
            {
                Id = x.Id,
                FarmerId = x.FarmerId,
                FarmerName = x.Farmer.FullName,
                CropName = x.CropName,
                Quantity = x.Quantity,
                Unit = x.Unit,
                PricePerUnit = x.PricePerUnit,
                Location = x.Location,
                Description = x.Description,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<CropListingResponseDto>> GetMineAsync(int farmerId, CancellationToken ct)
    {
        return await _db.CropListings
            .AsNoTracking()
            .Where(x => x.FarmerId == farmerId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new CropListingResponseDto
            {
                Id = x.Id,
                FarmerId = x.FarmerId,
                FarmerName = x.Farmer.FullName,
                CropName = x.CropName,
                Quantity = x.Quantity,
                Unit = x.Unit,
                PricePerUnit = x.PricePerUnit,
                Location = x.Location,
                Description = x.Description,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);
    }

    public async Task<CropListingResponseDto?> UpdateAsync(int farmerId, int id, UpdateCropListingDto dto, CancellationToken ct)
    {
        var listing = await _db.CropListings
            .SingleOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId, ct);

        if (listing is null)
        {
            return null;
        }

        if (listing.Status == "Sold")
        {
            throw new InvalidOperationException("Sold listings cannot be edited.");
        }

        listing.CropName = dto.CropName.Trim();
        listing.Quantity = dto.Quantity;
        listing.Unit = dto.Unit.Trim();
        listing.PricePerUnit = dto.PricePerUnit;
        listing.Location = dto.Location.Trim();
        listing.Description = dto.Description?.Trim();
        listing.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return await MapAsync(id, ct);
    }

    public async Task<CropListingResponseDto?> UpdateStatusAsync(int farmerId, int id, UpdateCropListingStatusDto dto, CancellationToken ct)
    {
        var listing = await _db.CropListings
            .SingleOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId, ct);

        if (listing is null)
        {
            return null;
        }

        var status = dto.Status.Trim();
        if (status is not ("Available" or "Sold" or "Unavailable"))
        {
            throw new ArgumentException("Status must be Available, Sold, or Unavailable.");
        }

        listing.Status = status;
        listing.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return await MapAsync(id, ct);
    }

    public async Task<bool> DeleteAsync(int farmerId, int id, CancellationToken ct)
    {
        var listing = await _db.CropListings
            .SingleOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId, ct);

        if (listing is null)
        {
            return false;
        }

        if (listing.Status == "Sold")
        {
            throw new InvalidOperationException("Sold listings cannot be removed.");
        }

        listing.Status = "Unavailable";
        listing.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return true;
    }

    private async Task<CropListingResponseDto> MapAsync(int id, CancellationToken ct)
    {
        var listing = await _db.CropListings
            .AsNoTracking()
            .Include(x => x.Farmer)
            .SingleAsync(x => x.Id == id, ct);

        return MapProjection(listing);
    }

    private static CropListingResponseDto MapProjection(CropListing x)
    {
        return new CropListingResponseDto
        {
            Id = x.Id,
            FarmerId = x.FarmerId,
            FarmerName = x.Farmer.FullName,
            CropName = x.CropName,
            Quantity = x.Quantity,
            Unit = x.Unit,
            PricePerUnit = x.PricePerUnit,
            Location = x.Location,
            Description = x.Description,
            Status = x.Status,
            CreatedAtUtc = x.CreatedAtUtc
        };
    }
}