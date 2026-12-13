using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface ICropMarketplaceService
{
    Task<List<CropMarketResponseDto>> GetAllAvailableCropListingAsync();

    Task<CropMarketResponseDto?> GetAvailableCropListingByIdAsync(int CropListId);

    Task<List<CropMarketResponseDto>> SearchAvailableCropListingAsync(string searchPhrase);

}