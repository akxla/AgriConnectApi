using AgriConnectApi.Data;
using AgriConnectApi.DTOs.Dashboard;
using AgriConnectApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services;

public class DashboardService(FarmerDbContext db) : IDashboardService
{
    public async Task<FarmerDashboardDto> GetAsync(int farmerId, CancellationToken ct)
    {
        var requests = db.SupplyRequests.Where(x => x.FarmerId == farmerId);
        var orders = db.Orders.Where(x => x.FarmerId == farmerId);

        return new FarmerDashboardDto
        {
            TotalSupplyRequests = await requests.CountAsync(ct),
            PendingSupplyRequests = await requests.CountAsync(x => x.Status == "Pending", ct),
            ActiveCropListings = await db.CropListings.CountAsync(x => x.FarmerId == farmerId && x.Status == "Available", ct),
            TotalOrders = await orders.CountAsync(ct),
            DeliveredOrders = await orders.CountAsync(x => x.Status == "Delivered", ct)
        };
    }
}