using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Services;

public class SupplierDashboardService : ISupplierDashboardService
{
    private readonly IQuotationService _quotationService;
    private readonly IOrderService _orderService;

    public SupplierDashboardService(IQuotationService quotationService,IOrderService orderService)
    {
        _quotationService = quotationService;
        _orderService = orderService;
    }

    public async Task<SupplierDashboardSummaryDto> GetDashboardSummaryAsync(int supplierId)
    {
        var pendingQuotations = await _quotationService.ViewMyQuotationsByStatusAsync(supplierId, "Pending");
        var approvedQuotations = await _quotationService.ViewMyQuotationsByStatusAsync(supplierId, "Approved");
        var rejectedQuotations = await _quotationService.ViewMyQuotationsByStatusAsync(supplierId, "Rejected");
        
        var completedOrders = await _orderService.GetOrdersByStatusAsync(supplierId, "Completed");


        var allOrders = await _orderService.ViewMyOrdersAsync(supplierId);

        return new SupplierDashboardSummaryDto
        {
            PendingQuotationCount = pendingQuotations.Count,
            ApprovedQuotationCount = approvedQuotations.Count,
            RejectedQuotationCount = rejectedQuotations.Count,
            CompletedOrdersCount = completedOrders.Count,
            ActiveOrdersCount = allOrders.Count - completedOrders.Count
        };
    }

    public async Task<NotificationResponseDto> GetNotificationsAsync(int supplierId)
    {
        var availableRequests = await _quotationService.ViewAvailableRequestsAsync(supplierId);
        var approvedQuotations = await _quotationService.ViewMyQuotationsByStatusAsync(supplierId, "Approved");
        var rejectedQuotations = await _quotationService.ViewMyQuotationsByStatusAsync(supplierId, "Rejected");
        var confirmedOrders = await _orderService.GetOrdersByStatusAsync(supplierId, "Confirmed");

        return new NotificationResponseDto
        {
            AvailableRequestCount = availableRequests.Count,
            ApprovedQuotationCount = approvedQuotations.Count,
            RejectedQuotationCount = rejectedQuotations.Count,
            NewOrderCount = confirmedOrders.Count
        };
    }
}