using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.Models;

public class Product
{
    [Key]
    public int ProductID {get; set;}

    [Required]
    [MaxLength(100)]
    public string ProductName {get; set;} = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Unit {get; set;} = string.Empty; //kg, L, Bag, Box, etc.
    
    [Required]
    [MaxLength(200)]
    public string Description {get; set;} = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Category {get; set;} = "Supplies"; //Supplies, Tools, Fertilizers, Seeds, Pesticides, Equipment, etc.

    public ICollection<SupplierInventory>? InventoryItems {get; set;}
}