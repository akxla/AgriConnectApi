using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

using AgriConnectApi.DTOs;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supplier")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet("products/{productId}")]
    public async Task<ActionResult<ProductResponseDto>> GetProductById(int productId)
    {
        var product = await _inventoryService.GetProductByIdAsync(productId);

        if (product == null)
            return NotFound(new {message = "Product not found"});

        return Ok(product);
    }

    [HttpPost("products")]
    public async Task<ActionResult<ProductResponseDto>> AddProduct([FromBody]AddProductDto productDto)
    {
        var product = await _inventoryService.AddProductAsync(productDto);

        if (product == null)
            return BadRequest(new { message = "Failed to Add Product." });
        
        return CreatedAtAction(nameof(GetProductById), new { productId = product.ProductID}, product);
    }

    [HttpGet("products")]
    public async Task<ActionResult<List<ProductResponseDto>>> GetAllProducts()
    {
        var products = await _inventoryService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("products/search")]
    public async Task<ActionResult<List<ProductResponseDto>>> SearchProducts(string searchPhrase)
    {
        var products = await _inventoryService.SearchProductsAsync(searchPhrase);
        return Ok(products);
    }
    
    [HttpGet("items/{productId}")]
    public async Task<ActionResult<InventoryResponseDto?>> GetInventoryItemById(int productId)
    {
        var supplierId = GetCurrentUserId();
        var item = await _inventoryService.GetInventoryItemByIdAsync(productId, supplierId);

        if (item == null)
            return NotFound(new { message = "Inventory item not found." });

        return Ok(item);

    }

    [HttpPost("items/{productId}")]
    public async Task<ActionResult<InventoryResponseDto>> AddInventoryItem(int productId, [FromBody]AddItemToInventoryDto inventoryDto)
    {
        var supplierId = GetCurrentUserId();
        var item = await _inventoryService.AddInventoryItemAsync(productId, inventoryDto, supplierId);

        if (item == null)
            return BadRequest(new { message = "Failed to add item to inventory." });

        return CreatedAtAction(nameof(GetInventoryItemById), new { productId = productId }, item);
    }
    
    [HttpPut("items/{productId}")]
    public async Task<ActionResult<InventoryResponseDto?>> UpdateInventoryItem(int productId, [FromBody]UpdateInventoryItemDto inventoryDto)
    {
        var supplierId = GetCurrentUserId();
        var item = await _inventoryService.UpdateInventoryItemAsync(productId, inventoryDto, supplierId);

        if (item == null)
            return NotFound(new { message = "Inventory item not found or no permission." });

        return Ok(item);
    }
    
    [HttpGet("inventory")]
    public async Task<ActionResult<List<InventoryResponseDto>>> GetMyEntireInventory()
    {
        var supplierId = GetCurrentUserId();
        var items = await _inventoryService.GetMyEntireInventoryAsync(supplierId);
        return Ok(items);
    }

    [HttpGet("inventory/search")]
    public async Task<ActionResult<List<InventoryResponseDto>>> SearchMyInventory([FromQuery] string searchPhrase)
    {
        var supplierId = GetCurrentUserId();
        var items = await _inventoryService.SearchMyInventoryAsync(supplierId, searchPhrase);
        return Ok(items);
    }

    [HttpDelete("items/{productId}")]
    public async Task<IActionResult> RemoveFromInventory(int productId)
    {
        var supplierId = GetCurrentUserId();
        var removed = await _inventoryService.RemoveFromInventoryAsync(productId, supplierId);

        if (!removed)
            return BadRequest(new { message = "Could not remove item. It may not exist or may have committed quantities in quotations." });

        return NoContent();
    }


    [HttpPost("items/{productId}/commit")]
    public async Task<IActionResult> CommitStock(int productId,[FromBody] decimal committingQuantity)
    {
        var supplierId = GetCurrentUserId();
        var result = await _inventoryService.CommitStockAsync(productId, committingQuantity, supplierId);

        if (!result)
            return BadRequest(new { message = "Insufficient free stock or invalid quantity." });

        return Ok(new { message = "Stock committed." });
    }

    [HttpPost("items/{productId}/free/{quotationId}")]
    [Authorize(Roles = "Supplier")]
    public async Task<IActionResult> FreeStock(int productId, int quotationId)
    {
        var supplierId = GetCurrentUserId();
        var result = await _inventoryService.FreeStockAsync(productId, quotationId, supplierId);

        if (!result)
            return BadRequest(new { message = "Failed to free stock." });

        return Ok(new { message = "Stock freed." });
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }

}