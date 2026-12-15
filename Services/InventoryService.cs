using Microsoft.EntityFrameworkCore;

using AgriConnectApi.Data;
using AgriConnectApi.DTOs; 
using AgriConnectApi.IServices;
using AgriConnectApi.Models;

namespace AgriConnectApi.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductResponseDto> GetProductByIdAsync(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        return MapToProductResponseDto(product!);
    }

    public async Task<ProductResponseDto> AddProductAsync(AddProductDto productDto)
    {
        var product = new Product
        {
            ProductName = productDto.ProductName,
            Unit = productDto.Unit,
            Description = productDto.Description,
            Category = productDto.Category
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return MapToProductResponseDto(product);
    }

    public async Task<List<ProductResponseDto>> GetAllProductsAsync()
    {
        var products = await _context.Products.ToListAsync();
        
        return products.Select(MapToProductResponseDto).ToList();
    }

    public async Task<List<ProductResponseDto>> SearchProductsAsync(string searchPhrase)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchPhrase))
        {

            var term = searchPhrase.Trim().ToLower();
            query = query.Where(p =>
                p.ProductName.ToLower().Contains(term) ||
                p.Category.ToLower().Contains(term) ||
                p.Description.ToLower().Contains(term));
        }

        var products = await query.ToListAsync();
        return products.Select(MapToProductResponseDto).ToList();
    }

    public async Task<InventoryResponseDto> AddInventoryItemAsync(int productId,AddItemToInventoryDto inventoryDto,int supplierId)
    {
        var product = await _context.Products.FindAsync(productId);

        if (product == null)
            return null!;

        var existingItem = await _context.SupplierInventories
            .FirstOrDefaultAsync(i => i.SupplierID == supplierId && i.ProductID == productId);

        if (existingItem != null)
            return null!;
        
        if (inventoryDto.Price < 0 || inventoryDto.AddingQuantity < 0)
            return null!;

        var item = new SupplierInventory
        {
            SupplierID = supplierId,
            ProductID = productId,
            PricePerUnit = inventoryDto.Price,
            Free_Stock_Quantity = inventoryDto.AddingQuantity,
            Committed_Quantity = 0m
        };

        _context.SupplierInventories.Add(item);
        await _context.SaveChangesAsync();

        item.Product = product;
        return MapToInventoryResponseDto(item);
    }

    public async Task<InventoryResponseDto?> UpdateInventoryItemAsync(
        int productId,
        UpdateInventoryItemDto inventoryDto,
        int supplierId)
    {
        var item = await _context.SupplierInventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.SupplierID == supplierId && i.ProductID == productId);

        if (item == null)
            return null;
        
        if (inventoryDto.Price < 0 || inventoryDto.FreeStockQuantity < 0)
            return null;

        item.PricePerUnit = inventoryDto.Price;
        item.Free_Stock_Quantity = inventoryDto.FreeStockQuantity;

        await _context.SaveChangesAsync();
        return MapToInventoryResponseDto(item);
    }

    public async Task<InventoryResponseDto?> GetInventoryItemByIdAsync(int productId, int supplierId)
    {
        var item = await _context.SupplierInventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.SupplierID == supplierId && i.ProductID == productId);

        if (item == null)
            return null;

        return MapToInventoryResponseDto(item);
    }

    public async Task<List<InventoryResponseDto>> GetMyEntireInventoryAsync(int supplierId)
    {
        var items = await _context.SupplierInventories
            .Include(i => i.Product)
            .Where(i => i.SupplierID == supplierId)
            .ToListAsync();

        return items.Select(MapToInventoryResponseDto).ToList();
    }

    public async Task<List<InventoryResponseDto>> SearchMyInventoryAsync(int supplierId, string searchPhrase)
    {
        var query = _context.SupplierInventories
            .Include(i => i.Product)
            .Where(i => i.SupplierID == supplierId);

        if (!string.IsNullOrWhiteSpace(searchPhrase))
        {
            var term = searchPhrase.Trim().ToLower();
            query = query.Where(i =>
                i.Product != null &&
                (i.Product.ProductName.ToLower().Contains(term) ||
                 i.Product.Category.ToLower().Contains(term)));
        }

        var items = await query.ToListAsync();
        return items.Select(MapToInventoryResponseDto).ToList();
    }

    public async Task<bool> RemoveFromInventoryAsync(int productId, int supplierId)
    {
        var item = await _context.SupplierInventories
            .FirstOrDefaultAsync(i => i.SupplierID == supplierId && i.ProductID == productId);

        if (item == null)
            return false;

        //no committed allowed 

        if (item.Committed_Quantity > 0)
            return false;

        _context.SupplierInventories.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    // Only commits when enough free stock exists; returns true if committed, false otherwise
    public async Task<bool> CommitStockAsync(int productId,decimal committingQuantity,int supplierId)
    {
        if (committingQuantity <= 0)
            return false;

        var item = await _context.SupplierInventories
            .FirstOrDefaultAsync(i => i.SupplierID == supplierId && i.ProductID == productId);

        if (item == null || item.Free_Stock_Quantity < committingQuantity)
            return false;

        item.Free_Stock_Quantity -= committingQuantity;
        item.Committed_Quantity += committingQuantity;

        await _context.SaveChangesAsync();
        return true;
    }

    // Only if VerificationStatus is "Pending" or "Rejected", or OrderSelectionStatus is "No"
    public async Task<bool> FreeStockAsync(int productId, int quotationId, int supplierId)
    {
        var quotation = await _context.Quotations
            .FirstOrDefaultAsync(q =>
                q.QuotationID == quotationId &&
                q.SupplierID == supplierId &&
                q.ProductID == productId);

        if (quotation == null)
            return false;

        bool canFree =quotation.VerificationStatus == "Pending" ||quotation.VerificationStatus == "Rejected" ||quotation.OrderSelectionStatus == "No";

        if (!canFree)
            return false;

        var item = await _context.SupplierInventories
            .FirstOrDefaultAsync(i => i.SupplierID == supplierId && i.ProductID == productId);

        if (item == null)
            return false;

        var qtyToFree = quotation.StockQuantity;
        if (qtyToFree <= 0)
            return true;

        item.Committed_Quantity -= qtyToFree;
        item.Free_Stock_Quantity += qtyToFree;

        await _context.SaveChangesAsync();
        return true;
    }





    // Mapping to dtos

    private static ProductResponseDto MapToProductResponseDto(Product product) => new()
    {
        ProductID = product.ProductID,
        ProductName = product.ProductName,
        Unit = product.Unit,
        Description = product.Description,
        Category = product.Category
    };

    private static InventoryResponseDto MapToInventoryResponseDto(SupplierInventory item) => new()
    {
        ProductID = item.ProductID,
        ProductName = item.Product?.ProductName ?? string.Empty,
        Category = item.Product?.Category ?? string.Empty,
        UnitPrice = item.PricePerUnit,
        FreeStockQuantity = item.Free_Stock_Quantity,
        CommittedQuantity = item.Committed_Quantity
    };
}