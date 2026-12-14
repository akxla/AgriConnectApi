using Microsoft.EntityFrameworkCore;

using AgriConnectApi.Data;
using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;

namespace AgriConnectApi.Services;

public class SupplierOrderService : ISupplierOrderService
{
    private readonly AppDbContext _context;

    public SupplierOrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SupplierOrderResponseDto>> ViewMyOrdersAsync(int supplierId)
    {
        var orders = await _context.Orders
            .Include(o => o.SupplyRequest)
            .Include(o => o.Quotation!)
                .ThenInclude(q => q.Product)
            .Where(o => o.Quotation != null && o.Quotation.SupplierID == supplierId)
            .ToListAsync();

        return orders.Select(MapToSupplierOrderResponseDto).ToList();
    }

    public async Task<SupplierOrderResponseDto?> GetOrderDetailsByIdAsync(int orderId, int supplierId)
    {
        var order = await _context.Orders
            .Include(o => o.SupplyRequest)
            .Include(o => o.Quotation!)
                .ThenInclude(q => q.Product)
            .FirstOrDefaultAsync(o =>
                o.OrderId == orderId &&
                o.Quotation != null &&
                o.Quotation.SupplierID == supplierId);

        if (order == null)
            return null;

        return MapToSupplierOrderResponseDto(order);
    }

    public async Task<List<SupplierOrderResponseDto>> GetOrdersByStatusAsync(int supplierId, string status)
    {
        var query = _context.Orders
            .Include(o => o.SupplyRequest)
            .Include(o => o.Quotation!)
                .ThenInclude(q => q.Product)
            .Where(o => o.Quotation != null && o.Quotation.SupplierID == supplierId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim().ToLower();
            query = query.Where(o => o.OrderStatus.ToLower() == normalizedStatus);
        }

        var orders = await query.ToListAsync();
        return orders.Select(MapToSupplierOrderResponseDto).ToList();
    }

    public async Task<SupplierOrderResponseDto?> UpdateDeliveryStatusAsync(int orderId, string status, int supplierId)
    {
        if (string.IsNullOrWhiteSpace(status))
            return null;

        var order = await _context.Orders
            .Include(o => o.SupplyRequest)
            .Include(o => o.Quotation!)
                .ThenInclude(q => q.Product)
            .FirstOrDefaultAsync(o =>
                o.OrderId == orderId &&
                o.Quotation != null &&
                o.Quotation.SupplierID == supplierId);

        if (order == null)
            return null;

        order.OrderStatus = status.Trim();
        await _context.SaveChangesAsync();

        return MapToSupplierOrderResponseDto(order);
    }

    // Mapping to the dto

    private static SupplierOrderResponseDto MapToSupplierOrderResponseDto(Order order) => new()
    {
        OrderId = order.OrderId,
        FarmerId = order.FarmerId,
        SupplyRequestId = order.SupplyRequestId,
        QuotationId = order.QuotationId,

        // Order Related Details from quotation
        ProductId = order.Quotation?.ProductID ?? 0,
        ProductName = order.Quotation?.Product?.ProductName ?? string.Empty,
        OrderedQuantity = order.Quotation?.Quantity ?? 0m,
        PricePerUnit = order.Quotation?.PricePerUnit ?? 0m,
        EstimatedDate = order.Quotation?.EstimatedDate ?? default,

        // From supply request
        DeliveryLocation = order.SupplyRequest?.DeliveryLocation ?? string.Empty,

        // Specific
        OrderStatus = order.OrderStatus,
        ConfirmedAtUtc = order.ConfirmedAtUtc
    };
}