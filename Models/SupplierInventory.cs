using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Models;

[PrimaryKey(nameof(SupplierID), nameof(ProductID))]
public class SupplierInventory
{
    public int SupplierID { get; set; }

    [ForeignKey(nameof(SupplierID))]
    public User? Supplier { get; set; }

    public int ProductID { get; set; }

    [ForeignKey(nameof(ProductID))]
    public Product? Product { get; set; }

    [Required]
    public decimal PricePerUnit { get; set; }

    [Required]
    public decimal Free_Stock_Quantity { get; set; }

    [Required]
    public decimal Committed_Quantity { get; set; }
}