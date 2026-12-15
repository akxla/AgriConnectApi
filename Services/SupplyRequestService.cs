using AgriConnectApi.Data;
using AgriConnectApi.DTOs.SupplyRequest;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services;

public class SupplyRequestService : ISupplyRequestService
{
    private readonly FarmerDbContext _db;

    public SupplyRequestService(FarmerDbContext db)
    {
        _db = db;
    }

    public async Task<SupplyRequestResponseDto> CreateAsync(int farmerId, CreateSupplyRequestDto dto, CancellationToken ct)
    {
        if (dto.PreferredDate < DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new ArgumentException("Preferred date cannot be in the past.");
        }

        var request = new SupplyRequest
        {
            FarmerId = farmerId,
            ItemName = dto.ItemName.Trim(),
            Quantity = dto.Quantity,
            Unit = dto.Unit.Trim(),
            DeliveryLocation = dto.DeliveryLocation.Trim(),
            PreferredDate = dto.PreferredDate
        };

        _db.SupplyRequests.Add(request);
        await _db.SaveChangesAsync(ct);

        return Map(request);
    }

    public async Task<IReadOnlyList<SupplyRequestResponseDto>> GetMineAsync(int farmerId, CancellationToken ct)
    {
        return await _db.SupplyRequests
            .AsNoTracking()
            .Where(x => x.FarmerId == farmerId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new SupplyRequestResponseDto
            {
                Id = x.Id,
                ItemName = x.ItemName,
                Quantity = x.Quantity,
                Unit = x.Unit,
                DeliveryLocation = x.DeliveryLocation,
                PreferredDate = x.PreferredDate,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);
    }

    public async Task<SupplyRequestResponseDto?> GetAsync(int farmerId, int id, CancellationToken ct)
    {
        var request = await _db.SupplyRequests
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId, ct);

        return request is null ? null : Map(request);
    }

    public async Task<SupplyRequestResponseDto?> UpdateAsync(int farmerId, int id, UpdateSupplyRequestDto dto, CancellationToken ct)
    {
        var request = await _db.SupplyRequests
            .SingleOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId, ct);

        if (request is null)
        {
            return null;
        }

        if (request.Status != "Pending")
        {
            throw new InvalidOperationException("Only pending requests can be edited.");
        }

        if (dto.PreferredDate < DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new ArgumentException("Preferred date cannot be in the past.");
        }

        request.ItemName = dto.ItemName.Trim();
        request.Quantity = dto.Quantity;
        request.Unit = dto.Unit.Trim();
        request.DeliveryLocation = dto.DeliveryLocation.Trim();
        request.PreferredDate = dto.PreferredDate;
        request.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return Map(request);
    }

    public async Task<bool> CancelAsync(int farmerId, int id, CancellationToken ct)
    {
        var request = await _db.SupplyRequests
            .SingleOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId, ct);

        if (request is null)
        {
            return false;
        }

        if (request.Status is "Fulfilled" or "Cancelled")
        {
            throw new InvalidOperationException("Request cannot be cancelled.");
        }

        request.Status = "Cancelled";
        request.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return true;
    }

    private static SupplyRequestResponseDto Map(SupplyRequest x)
    {
        return new SupplyRequestResponseDto
        {
            Id = x.Id,
            ItemName = x.ItemName,
            Quantity = x.Quantity,
            Unit = x.Unit,
            DeliveryLocation = x.DeliveryLocation,
            PreferredDate = x.PreferredDate,
            Status = x.Status,
            CreatedAtUtc = x.CreatedAtUtc
        };
    }
}