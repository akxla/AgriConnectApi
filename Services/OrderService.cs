using AgriConnectApi.Data;
using AgriConnectApi.DTOs.Order;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services;

public class OrderService : IOrderService
{
    private readonly FarmerDbContext _db;

    public OrderService(FarmerDbContext db)
    {
        _db = db;
    }

    public async Task<OrderResponseDto> ConfirmAsync(int farmerId, ConfirmOrderDto dto, CancellationToken ct)
    {
        var request = await _db.SupplyRequests
            .SingleOrDefaultAsync(x => x.Id == dto.SupplyRequestId && x.FarmerId == farmerId, ct)
            ?? throw new KeyNotFoundException("Supply request not found.");

        if (request.Status is "Cancelled" or "Rejected" or "Fulfilled")
        {
            throw new InvalidOperationException("This request cannot be ordered.");
        }

        if (await _db.Orders.AnyAsync(x => x.QuotationId == dto.QuotationId, ct))
        {
            throw new InvalidOperationException("Quotation ID has already been used.");
        }

        var order = new Order
        {
            FarmerId = farmerId,
            SupplyRequestId = request.Id,
            QuotationId = dto.QuotationId.Trim(),
            AgreedAmount = dto.AgreedAmount
        };

        _db.Orders.Add(order);
        request.Status = "PartiallyFulfilled";
        request.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return Map(order);
    }

    public async Task<IReadOnlyList<OrderResponseDto>> GetMineAsync(int farmerId, CancellationToken ct)
    {
        return await _db.Orders
            .AsNoTracking()
            .Where(x => x.FarmerId == farmerId)
            .OrderByDescending(x => x.ConfirmedAtUtc)
            .Select(x => new OrderResponseDto
            {
                Id = x.Id,
                SupplyRequestId = x.SupplyRequestId,
                QuotationId = x.QuotationId,
                AgreedAmount = x.AgreedAmount,
                Status = x.Status,
                ConfirmedAtUtc = x.ConfirmedAtUtc
            })
            .ToListAsync(ct);
    }

    public async Task<OrderResponseDto?> GetAsync(int farmerId, int id, CancellationToken ct)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId, ct);

        return order is null ? null : Map(order);
    }

    public async Task<bool> CancelAsync(int farmerId, int id, CancellationToken ct)
    {
        var order = await _db.Orders
            .SingleOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId, ct);

        if (order is null)
        {
            return false;
        }

        if (order.Status is "Dispatched" or "Delivered")
        {
            throw new InvalidOperationException("Dispatched or delivered orders cannot be cancelled.");
        }

        order.Status = "Cancelled";
        await _db.SaveChangesAsync(ct);

        return true;
    }

    private static OrderResponseDto Map(Order x)
    {
        return new OrderResponseDto
        {
            Id = x.Id,
            SupplyRequestId = x.SupplyRequestId,
            QuotationId = x.QuotationId,
            AgreedAmount = x.AgreedAmount,
            Status = x.Status,
            ConfirmedAtUtc = x.ConfirmedAtUtc
        };
    }
}