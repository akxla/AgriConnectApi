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
        var results = await (
            from o in _context.Orders.Include(x => x.SupplyRequest)
            join q in _context.Quotations.Include(x => x.Product)
                on o.QuotationId equals q.QuotationID.ToString()
            where q.SupplierID == supplierId
            select new { Order = o, Quotation = q }
        ).ToListAsync();

        return results.Select(x => MapToSupplierOrderResponseDto(x.Order, x.Quotation)).ToList();
    }

    public async Task<SupplierOrderResponseDto?> GetOrderDetailsByIdAsync(int orderId, int supplierId)
    {
        var result = await (
            from o in _context.Orders.Include(x => x.SupplyRequest)
            join q in _context.Quotations.Include(x => x.Product)
                on o.QuotationId equals q.QuotationID.ToString()
            where o.Id == orderId && q.SupplierID == supplierId
            select new { Order = o, Quotation = q }
        ).FirstOrDefaultAsync();

        if (result == null)
            return null;

        return MapToSupplierOrderResponseDto(result.Order, result.Quotation);
    }

    public async Task<List<SupplierOrderResponseDto>> GetOrdersByStatusAsync(int supplierId, string status)
    {
        var query =
            from o in _context.Orders.Include(x => x.SupplyRequest)
            join q in _context.Quotations.Include(x => x.Product)
                on o.QuotationId equals q.QuotationID.ToString()
            where q.SupplierID == supplierId
            select new { Order = o, Quotation = q };

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim().ToLower();
            query = query.Where(x => x.Order.Status.ToLower() == normalizedStatus);
        }

        var results = await query.ToListAsync();
        return results.Select(x => MapToSupplierOrderResponseDto(x.Order, x.Quotation)).ToList();
    }

    public async Task<SupplierOrderResponseDto?> UpdateDeliveryStatusAsync(int orderId, string status, int supplierId)
    {
        if (string.IsNullOrWhiteSpace(status))
            return null;

        var result = await (
            from o in _context.Orders.Include(x => x.SupplyRequest)
            join q in _context.Quotations.Include(x => x.Product)
                on o.QuotationId equals q.QuotationID.ToString()
            where o.Id == orderId && q.SupplierID == supplierId
            select new { Order = o, Quotation = q }
        ).FirstOrDefaultAsync();

        if (result == null)
            return null;

        result.Order.Status = status.Trim();
        await _context.SaveChangesAsync();

        return MapToSupplierOrderResponseDto(result.Order, result.Quotation);
    }

    private static SupplierOrderResponseDto MapToSupplierOrderResponseDto(Order order, Quotation quotation) => new()
    {
        OrderId = order.Id,
        FarmerId = order.FarmerId,
        SupplyRequestId = order.SupplyRequestId,
        QuotationId = quotation.QuotationID,

        // Order Related Details from quotation
        ProductId = quotation.ProductID,
        ProductName = quotation.Product?.ProductName ?? string.Empty,
        OrderedQuantity = quotation.StockQuantity,
        PricePerUnit = quotation.PricePerUnit,
        EstimatedDate = quotation.EstimatedDate,

        // From supply request
        DeliveryLocation = order.SupplyRequest?.DeliveryLocation ?? string.Empty,

        // Specific
        OrderStatus = order.Status,
        ConfirmedAtUtc = order.ConfirmedAtUtc
    };
}
