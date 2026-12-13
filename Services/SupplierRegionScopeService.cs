using Microsoft.EntityFrameworkCore;

using AgriConnectApi.Data;
using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;

namespace AgriConnectApi.Services;

public class SupplierRegionScopeService : ISupplierRegionScopeService
{
    private readonly AppDbContext _context;

    public SupplierRegionScopeService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<RegionResponseDto> AddNewRegionAsync(string newRegionName)
    {
        if (string.IsNullOrWhiteSpace(newRegionName))
            return null!;

        var normalizedName = newRegionName.Trim().ToLower();

        var existing = await _context.Regions
            .FirstOrDefaultAsync(r => r.RegionName.ToLower() == normalizedName);

        if (existing != null)
            return null!;

        var region = new Region
        {
            RegionName = normalizedName
        };

        _context.Regions.Add(region);
        await _context.SaveChangesAsync();

        return MapToRegionResponseDto(region);
    }

    public async Task<List<RegionResponseDto>> GetAllRegionsAsync()
    {
        var regions = await _context.Regions.ToListAsync();
        return regions.Select(MapToRegionResponseDto).ToList();
    }

    public async Task<List<RegionResponseDto>> SearchRegionsAsync(string searchphrase)
    {
        var query = _context.Regions.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchphrase))
        {
            var term = searchphrase.Trim().ToLower();
            query = query.Where(r => r.RegionName.ToLower().Contains(term));
        }

        var regions = await query.ToListAsync();
        return regions.Select(MapToRegionResponseDto).ToList();
    }



    public async Task<bool> AddRegionToSupplierScopeAsync(int supplierId, int regionId)
    {
        var regionExists = await _context.Regions.AnyAsync(r => r.RegionID == regionId);
        if (!regionExists)
            return false;

        var alreadyAssigned = await _context.SupplierRegionScopes
            .AnyAsync(s => s.SupplierID == supplierId && s.RegionID == regionId);

        if (alreadyAssigned)
            return false;

        var scope = new SupplierRegionScope
        {
            SupplierID = supplierId,
            RegionID = regionId
        };

        _context.SupplierRegionScopes.Add(scope);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<RegionResponseDto>> GetAllMyRegionScopesAsync(int supplierId)
    {
        var regions = await _context.SupplierRegionScopes
            .Include(s => s.Region)
            .Where(s => s.SupplierID == supplierId && s.Region != null)
            .Select(s => s.Region!)
            .ToListAsync();

        return regions.Select(MapToRegionResponseDto).ToList();
    }

    public async Task<List<RegionResponseDto>> SearchMyRegionScopesAsync(int supplierId, string searchphrase)
    {
        var query = _context.SupplierRegionScopes
            .Include(s => s.Region)
            .Where(s => s.SupplierID == supplierId && s.Region != null);

        if (!string.IsNullOrWhiteSpace(searchphrase))
        {
            var term = searchphrase.Trim().ToLower();
            query = query.Where(s => s.Region!.RegionName.ToLower().Contains(term));
        }

        var regions = await query
            .Select(s => s.Region!)
            .ToListAsync();

        return regions.Select(MapToRegionResponseDto).ToList();
    }

    public async Task<bool> RemoveFromMyScopeAsync(int supplierId, int regionId)
    {
        var scope = await _context.SupplierRegionScopes
            .FirstOrDefaultAsync(s => s.SupplierID == supplierId && s.RegionID == regionId);

        if (scope == null)
            return false;

        _context.SupplierRegionScopes.Remove(scope);
        await _context.SaveChangesAsync();
        return true;
    }

// added to make it easy for quotation.
    public async Task<bool> IsInScopeAsync(string address, int supplierId)
    {
    if (string.IsNullOrWhiteSpace(address))
        return false;

    var myScopes = await GetAllMyRegionScopesAsync(supplierId);
    if (myScopes.Count == 0)
        return false;

    var lowerAddress = address.Trim().ToLower();

    return myScopes.Any(r =>
        !string.IsNullOrWhiteSpace(r.RegionName) &&
        lowerAddress.Contains(r.RegionName.Trim().ToLower()));
    }

    // Dto to map

    private static RegionResponseDto MapToRegionResponseDto(Region region) => new()
    {
        RegionID = region.RegionID,
        RegionName = region.RegionName
    };
}