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
    public string Category {get; set;} = ""; //Supplies, Tools, Fertilizers, Seeds, Pesticides, Equipment, etc.
}

//for Inventory Items
public class AddItemToInventoryDto
{
    public decimal Price {get; set;}
    public int AddingQuantity {get; set;}
}

public class UpdateInventoryItemDto
{
    public decimal Price {get; set;}
    public int FreeStockQuantity {get; set;}
}
public class InventoryResponseDto
{
    public int ProductID {get; set;}
    public string ProductName {get; set;} = string.Empty;
    public string Category {get; set;} = string.Empty;
    public decimal UnitPrice {get; set;}
    public int FreeStockQuantity {get; set;}
    public int CommittedQuantity {get; set;}
    //Quotation list for commited.
}

