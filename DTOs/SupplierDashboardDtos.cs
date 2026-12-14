namespace AgriConnectApi.DTOs;

public class SupplierDashboardSummaryDto
{
    public int PendingQuotationCount { get; set; }
    public int ApprovedQuotationCount { get; set; }
    public int RejectedQuotationCount { get; set; }
    public int ActiveOrdersCount { get; set; }
    public int CompletedOrdersCount { get; set; }  

}

public class NotificationResponseDto
{
    public int AvailableRequestCount { get; set; }
    public int ApprovedQuotationCount { get; set; }
    public int RejectedQuotationCount { get; set; }
    public int NewOrderCount { get; set; }

}