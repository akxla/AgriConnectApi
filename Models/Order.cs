namespace FarmerService.Models;
public class Order
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public int SupplyRequestId { get; set; }
    // SupplierService owns this identifier; it is not a local FK.
    public string QuotationId { get; set; } = "";
    public decimal AgreedAmount { get; set; }
    public string Status { get; set; } = "Confirmed"; 
    public DateTime ConfirmedAtUtc { get; set; } = DateTime.UtcNow;
    public Farmer Farmer { get; set; } = null!;
    public SupplyRequest SupplyRequest { get; set; } = null!;
}
