namespace AgriConnectApi.DTOs;

//For Global Product list
public class AddProductDto
{
    public string ProductName {get; set;} = string.Empty;
    public string Unit {get; set;} = string.Empty; //kg, L, Bag, Box, etc.
    public string Description {get; set;} = string.Empty;
    public string Category {get; set;} = "Supplies"; //Supplies, Tools, Fertilizers, Seeds, Pesticides, Equipment, etc.
}

public class ProductResponseDto
{
    public int ProductID {get; set;}
    public string ProductName {get; set;} = string.Empty;
    public string Unit {get; set;} = string.Empty; //kg, L, Bag, Box, etc.
    public string Description {get; set;} = string.Empty;
    public string Category {get; set;} = string.Empty;
}

//for Inventory Items
public class AddItemToInventoryDto
{
    public decimal Price {get; set;}
    public decimal AddingQuantity {get; set;}
}

public class UpdateInventoryItemDto
{
    public decimal Price {get; set;}
    public decimal FreeStockQuantity {get; set;}
}
public class InventoryResponseDto
{
    public int ProductID {get; set;}
    public string ProductName {get; set;} = string.Empty;
    public string Category {get; set;} = string.Empty;
    public decimal UnitPrice {get; set;}
    public decimal FreeStockQuantity {get; set;}
    public decimal CommittedQuantity {get; set;}
    //Quotation list for commited.
}

