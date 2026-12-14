using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface ISupplierOrderService
{
Task<List<SupplierOrderResponseDto>> ViewMyOrdersAsync(int supplierId);

Task<SupplierOrderResponseDto?> GetOrderDetailsByIdAsync(int orderId, int supplierId);

Task<List<SupplierOrderResponseDto>> GetOrdersByStatusAsync(int supplierId, string status);

Task<SupplierOrderResponseDto?> UpdateDeliveryStatusAsync(int orderId, string status, int supplierId);

}