namespace AgriConnectApi.DTOs.Dashboard;

public class FarmerDashboardDto
{
    // Total number of supply requests submitted by the farmer.
    public int TotalSupplyRequests { get; set; }

    // Number of supply req pending.
    public int PendingSupplyRequests { get; set; }

    public int ActiveCropListings { get; set; }

    public int TotalOrders { get; set; }

    public int DeliveredOrders { get; set; }

}