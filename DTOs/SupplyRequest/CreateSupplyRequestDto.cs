using System.ComponentModel.DataAnnotations;
namespace AgriConnectApi.DTOs.SupplyRequest;
public class CreateSupplyRequestDto
{
    [Required] 
    [StringLength(120)] 
    public string ItemName { get; set; } = "";
    
    [Range(0.01, 100000000)] 
    public decimal Quantity { get; set; }
    
    [Required] 
    [StringLength(30)] 
    public string Unit { get; set; } = "";
    
    [Required] 
    [StringLength(300)] 
    public string DeliveryLocation { get; set; } = "";
    
    [Required] 
    public DateOnly PreferredDate { get; set; }

}
