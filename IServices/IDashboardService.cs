using AgriConnectApi.DTOs.Dashboard;

namespace AgriConnectApi.IServices;

public interface IDashboardService
{
    Task<FarmerDashboardDto> GetAsync(int farmerId, CancellationToken ct);
}