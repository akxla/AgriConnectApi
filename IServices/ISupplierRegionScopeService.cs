using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface ISupplierRegionScopeService
{
    Task<RegionResponseDto> AddNewRegionAsync(string newRegionName );

    Task<List<RegionResponseDto>> GetAllRegionsAsync();

    //Task<RegionResponseDto?> GetRegionByIdAsync(int regionId);

    Task<List<RegionResponseDto>> SearchRegionsAsync(string searchphrase);

    
    Task<bool> AddRegionToSupplierScopeAsync(int supplierId, int regionId);

    Task<List<RegionResponseDto>> GetAllMyRegionScopesAsync(int supplierId);

    Task<List<RegionResponseDto>> SearchMyRegionScopesAsync(int supplierId, string searchphrase);

    Task<bool> RemoveFromMyScopeAsync(int supplierId, int regionId);

}