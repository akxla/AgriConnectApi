using AgriConnectApi.DTOs.AdminReports;

namespace AgriConnectApi.IServices
{
    public interface IAdminReportsService
    {
        Task<AdminReportsDto> GetReportsAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? category);
    }
}
