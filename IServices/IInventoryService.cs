using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface IInventoryService
{
    //product
    Task<ProductResponseDto> AddProductAsync(AddProductDto productDto);
    Task<ProductResponseDto> GetProductByIdAsync(int productId);
    Task<List<ProductResponseDto>> GetAllProductsAsync();
    Task<List<ProductResponseDto>> SearchProductsAsync(string searchPhrase);

    //inventory things
    Task<InventoryResponseDto> AddInventoryItemAsync(int productId, AddItemToInventoryDto inventoryDto, int supplierId);
    Task<InventoryResponseDto?> UpdateInventoryItemAsync(int productId, UpdateInventoryItemDto inventoryDto, int supplierId);
    Task<InventoryResponseDto?> GetInventoryItemByIdAsync(int productId, int supplierId);
    Task<List<InventoryResponseDto>> GetMyEntireInventoryAsync(int supplierId);
    Task<List<InventoryResponseDto>> SearchMyInventoryAsync(int supplierId, string searchPhrase);

    // cannot remove from inventory if there are committed quantities in quotations
    Task<bool> RemoveFromInventoryAsync(int productId, int supplierId);

    // only when commits and says if it could or not. if it could mean it did commit
    Task<bool> CommitStockAsync(int productId, decimal committingQuantity,  int supplierId);

    //only if verificationstatus pending or rejected. or OrderSelectionStatus = No.
    // only can happen with a status change or delete or update inside a method
    Task<bool> FreeStockAsync(int productId, int quotaionId, int supplierId);

}