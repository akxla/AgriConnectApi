using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.DTOs.Order;

public class ConfirmOrderDto
{
    // ID of the supply request for which the order is being confirmed.
    [Required]
    public int SupplyRequestId { get; set; }


    [Required]
    [StringLength(100)]
    public string QuotationId { get; set; } = string.Empty;

    // Final agreed amount for the order.
    [Range(0.01, 100000000)]
    public decimal AgreedAmount { get; set; }
}