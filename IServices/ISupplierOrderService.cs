using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface IOrderService
{
Task<List<OrderResponseDto>> ViewMyOrdersAsync(int supplierId);

Task<OrderResponseDto?> GetOrderDetailsByIdAsync(int orderId, int supplierId);

Task<List<OrderResponseDto>> GetOrdersByStatusAsync(int supplierId, string status);

Task<OrderResponseDto?> UpdateDeliveryStatusAsync(int orderId, string status, int supplierId);

}