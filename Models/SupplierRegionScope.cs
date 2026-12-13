using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Models;

[PrimaryKey(nameof(SupplierID), nameof(RegionID))]
public class SupplierRegionScope
{
    public int SupplierID { get; set; }

    [ForeignKey(nameof(SupplierID))]
    public User? Supplier { get; set; }

    public int RegionID { get; set; }

    [ForeignKey(nameof(RegionID))]
    public Region? Region { get; set; }
}