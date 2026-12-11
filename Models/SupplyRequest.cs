namespace FarmerService.Models;
public class SupplyRequest
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateOnly PreferredDate { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public Farmer Farmer { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = new List<Order>();

}
