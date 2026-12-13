using System;

namespace AgriConnectApi.DTOs.SupplyRequest;

public class SupplyRequestResponseDto
{
    public int Id { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public string Unit { get; set; } = string.Empty;

    public string DeliveryLocation { get; set; } = string.Empty;

    public DateOnly PreferredDate { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAtUtc { get; set; }
}
