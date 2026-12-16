using Microsoft.EntityFrameworkCore;

using AgriConnectApi.Data;
using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;

namespace AgriConnectApi.Services;

public class CropMarketplaceService : ICropMarketplaceService
{
    private readonly AppDbContext _context;

    public CropMarketplaceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CropMarketResponseDto>> GetAllAvailableCropListingAsync()
    {
        var listings = await _context.CropListings
            .Include(c => c.Farmer)
            .Where(c => c.Status == "Available")
            .ToListAsync();

        return listings.Select(MapToCropMarketResponseDto).ToList();
    }

    public async Task<CropMarketResponseDto?> GetAvailableCropListingByIdAsync(int CropListId)
    {
        var listing = await _context.CropListings
            .Include(c => c.Farmer)
            .FirstOrDefaultAsync(c => c.Id == CropListId && c.Status == "Available");

        if (listing == null)
            return null;

        return MapToCropMarketResponseDto(listing);
    }

    public async Task<List<CropMarketResponseDto>> SearchAvailableCropListingAsync(string searchPhrase)
    {
        var query = _context.CropListings
            .Include(c => c.Farmer)
            .Where(c => c.Status == "Available");

        if (!string.IsNullOrWhiteSpace(searchPhrase))
        {
            var term = searchPhrase.Trim().ToLower();
            query = query.Where(c =>
                c.CropName.ToLower().Contains(term) ||
                c.Location.ToLower().Contains(term) ||
                (c.Description != null && c.Description.ToLower().Contains(term)));
        }

        var listings = await query.ToListAsync();
        return listings.Select(MapToCropMarketResponseDto).ToList();
    }

// mapping to dto thing

    // FarmerPhoneNumber maps from the User model db 
    private static CropMarketResponseDto MapToCropMarketResponseDto(CropListing listing) => new()
    {
        CropListId = listing.Id,
        FarmerId = listing.FarmerId,
        FarmerPhoneNumber = listing.Farmer?.PhoneNumber ?? string.Empty,
        CropName = listing.CropName,
        Quantity = listing.Quantity,
        Unit = listing.Unit,
        PricePerUnit = listing.PricePerUnit,
        Location = listing.Location,
        Description = listing.Description,
        CreatedAtUtc = listing.CreatedAtUtc
    };
}