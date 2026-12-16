namespace AgriConnectApi.DTOs.AdminReports
{
    public class AdminReportsDto
    {
        public DateTime GeneratedAtUtc { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Category { get; set; } = "all";

        public object? FarmerReport { get; set; }
        public object? SupplyReport { get; set; }
        public object? QuotationReport { get; set; }
        public object? OrderReport { get; set; }
        public object? OfficerActivityReport { get; set; }
    }
}
