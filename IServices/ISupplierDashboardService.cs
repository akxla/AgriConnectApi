using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface ISupplierDashboardService
{
    Task<SupplierDashboardSummaryDto> GetDashboardSummaryAsync(int supplierId);
    Task<NotificationResponseDto> GetNotificationsAsync(int supplierId);
}