using Microsoft.EntityFrameworkCore;


using AgriConnectApi.Data;
using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;

namespace AgriConnectApi.Services;

public class QuotationService : IQuotationService
{
    private readonly AppDbContext _context;
    private readonly ISupplierRegionScopeService _regionScopeService;
    private readonly IInventoryService _inventoryService;

    public QuotationService(AppDbContext context, ISupplierRegionScopeService regionScopeService, IInventoryService inventoryService)
    {
        _context = context;
        _regionScopeService = regionScopeService;
        _inventoryService = inventoryService;
    }


    // I Assumes farmer delivery location has no typos and region names are unique. If 
    // Even if that wouldn't break the system


    // Supply Requests 

    public async Task<List<SupplyRequestResponseDto>> ViewAvailableRequestsAsync(int supplierId)
    {
        var pendingRequests = await _context.SupplyRequests
            .Where(sr => sr.Status == "Pending")
            .ToListAsync();

        var scopedRequests = new List<SupplyRequestResponseDto>();

        foreach (var sr in pendingRequests)
        {
            if (await _regionScopeService.IsInScopeAsync(sr.DeliveryLocation, supplierId))
            {
                scopedRequests.Add(MapToSupplyRequestResponseDto(sr));
            }
        }

        return scopedRequests;
    }

    public async Task<SupplyRequestResponseDto?> GetRequestsDetailsByIdAsync(int requestId, int supplierId)
    {
        var request = await _context.SupplyRequests
            .FirstOrDefaultAsync(sr => sr.RequestID == requestId && sr.Status == "Pending");

        if (request == null || !await _regionScopeService.IsInScopeAsync(request.DeliveryLocation, supplierId))
            return null;

        return MapToSupplyRequestResponseDto(request);
    }

    public async Task<List<SupplyRequestResponseDto>> SearchRequestsAsync(string searchPhrase, int supplierId)
    {
        var query = _context.SupplyRequests
            .Where(sr => sr.Status == "Pending");

        if (!string.IsNullOrWhiteSpace(searchPhrase))
        {
            var term = searchPhrase.Trim().ToLower();
            query = query.Where(sr =>
                sr.ItemName.ToLower().Contains(term));
        }

        var requests = await query.ToListAsync();
        var scopedRequests = new List<SupplyRequestResponseDto>();

        foreach (var sr in requests)
        {
            if (await _regionScopeService.IsInScopeAsync(sr.DeliveryLocation, supplierId))
            {
                scopedRequests.Add(MapToSupplyRequestResponseDto(sr));
            }
        }

        return scopedRequests;
    }

    // crud for quotation 

    public async Task<QuotationResponseDto> CreateQuotationAsync(int requestID,int productId,MakeAQuoteToARequestDto quotationDto,int supplierId)
    {
        var request = await _context.SupplyRequests
            .FirstOrDefaultAsync(sr => sr.RequestID == requestID && sr.Status == "Pending");

        if (request == null || !await _regionScopeService.IsInScopeAsync(request.DeliveryLocation, supplierId))
            return null!;

        var productExists = await _context.Products.AnyAsync(p => p.ProductID == productId);
        if (!productExists)
            return null!;

        if (quotationDto.PricePerUnit < 0 || quotationDto.StockQuantity <= 0)
            return null!;

        var committed = await _inventoryService.CommitStockAsync(productId, quotationDto.StockQuantity, supplierId);
        if (!committed)
            return null!;

        var quotation = new Quotation
        {
            RequestID = requestID,
            SupplierID = supplierId,
            ProductID = productId,
            PricePerUnit = quotationDto.PricePerUnit,
            StockQuantity = quotationDto.StockQuantity,
            EstimatedDate = quotationDto.EstimatedDate,
            CreatedAt = DateTime.UtcNow,
            VerificationStatus = "Pending",
            OrderSelectionStatus = "Pending"
        };

        _context.Quotations.Add(quotation);
        await _context.SaveChangesAsync();

        return MapToQuotationResponseDto(quotation);
    }

    public async Task<List<QuotationResponseDto>> ViewMyQuotationsAsync(int supplierId)
    {
        var quotations = await _context.Quotations
            .Where(q => q.SupplierID == supplierId)
            .ToListAsync();

        return quotations.Select(MapToQuotationResponseDto).ToList();
    }

    public async Task<List<QuotationResponseDto>> ViewMyQuotationsByStatusAsync(int supplierId, string status)
    {
        var query = _context.Quotations
            .Where(q => q.SupplierID == supplierId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalized = status.Trim().ToLower();
            query = query.Where(q => q.VerificationStatus.ToLower() == normalized);
        }

        var quotations = await query.ToListAsync();
        return quotations.Select(MapToQuotationResponseDto).ToList();
    }

    public async Task<QuotationResponseDto?> ViewQuotationDetailsByIdAsync(int quotationId, int supplierId)
    {
        var quotation = await _context.Quotations
            .FirstOrDefaultAsync(q => q.QuotationID == quotationId && q.SupplierID == supplierId);

        if (quotation == null)
            return null;

        return MapToQuotationResponseDto(quotation);
    }

    // Only if VerificationStatus is Pending
    public async Task<bool> DeleteQuotationAsync(int quotationId, int supplierId)
    {
        var quotation = await _context.Quotations
            .FirstOrDefaultAsync(q => q.QuotationID == quotationId && q.SupplierID == supplierId);

        if (quotation == null)
            return false;

        if (quotation.VerificationStatus != "Pending")
            return false;
        
        var freed = await _inventoryService.FreeStockAsync(quotation.ProductID, quotation.QuotationID, supplierId);
        if (!freed)
            return false;

        _context.Quotations.Remove(quotation);
        await _context.SaveChangesAsync();
        return true;
    }

    // Only if VerificationStatus is Pending
    public async Task<QuotationResponseDto?> UpdateQuotationAsync(int quotationId,MakeAQuoteToARequestDto quotationRequest,int supplierId)
    {
        var quotation = await _context.Quotations
            .FirstOrDefaultAsync(q => q.QuotationID == quotationId && q.SupplierID == supplierId);

        if (quotation == null)
            return null;

        if (quotation.VerificationStatus != "Pending")
            return null;

        if (quotationRequest.PricePerUnit < 0 || quotationRequest.StockQuantity <= 0)
            return null;
        
        var previousQuantity = quotation.StockQuantity;

        var freed = await _inventoryService.FreeStockAsync(quotation.ProductID, quotation.QuotationID, supplierId);
        if (!freed)
            return null;

        var committed = await _inventoryService.CommitStockAsync(quotation.ProductID, quotationRequest.StockQuantity, supplierId);
        if (!committed)
        {
            await _inventoryService.CommitStockAsync(quotation.ProductID, previousQuantity, supplierId);
            return null;
        }

        quotation.PricePerUnit = quotationRequest.PricePerUnit;
        quotation.StockQuantity = quotationRequest.StockQuantity;
        quotation.EstimatedDate = quotationRequest.EstimatedDate;

        await _context.SaveChangesAsync();
        return MapToQuotationResponseDto(quotation);
    }

    // Map to dto

    private static SupplyRequestResponseDto MapToSupplyRequestResponseDto(SupplyRequest sr) => new()
    {
        SupplyRequestID = sr.RequestID,
        ItemName = sr.ItemName,
        Unit = sr.Unit,
        RequestedQuantity = sr.RequestedQuantity,
        PreferredDate = sr.PreferredDate,
        DeliveryLocation = sr.DeliveryLocation,
        CreatedAt = sr.CreatedAt
    };

    private static QuotationResponseDto MapToQuotationResponseDto(Quotation q) => new()
    {
        QuotationID = q.QuotationID,
        RequestID = q.RequestID,
        SupplierID = q.SupplierID,
        ProductID = q.ProductID,
        PricePerUnit = q.PricePerUnit,
        StockQuantity = q.StockQuantity,
        EstimatedDate = q.EstimatedDate,
        CreatedAt = q.CreatedAt,
        VerificationStatus = q.VerificationStatus,
        OrderSelectionStatus = q.OrderSelectionStatus
    };
}