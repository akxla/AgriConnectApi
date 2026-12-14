using AgriConnectApi.DTOs.CropListing;

namespace AgriConnectApi.IServices;

public interface ICropListingService
{
    // Creates a new crop listing for a farmer.
    Task<CropListingResponseDto> CreateAsync(
        int farmerId,
        CreateCropListingDto dto,
        CancellationToken ct);

    // Retrieves all available crop listings for browsing.
    Task<IReadOnlyList<CropListingResponseDto>> BrowseAsync(
        CancellationToken ct);

    // Retrieves all crop listings created by a specific farmer.
    Task<IReadOnlyList<CropListingResponseDto>> GetMineAsync(
        int farmerId,
        CancellationToken ct);

    // Updates an existing crop listing belonging to a farmer.
    // Returns null if the listing does not exist.
    Task<CropListingResponseDto?> UpdateAsync(
        int farmerId,
        int id,
        UpdateCropListingDto dto,
        CancellationToken ct);

    // Updates the status of an existing crop listing.
    // Returns null if the listing does not exist.
    Task<CropListingResponseDto?> UpdateStatusAsync(
        int farmerId,
        int id,
        UpdateCropListingStatusDto dto,
        CancellationToken ct);

    // Deletes a crop listing belonging to a farmer.
    // Returns true if the deletion is successful.
    Task<bool> DeleteAsync(
        int farmerId,
        int id,
        CancellationToken ct);
        
}