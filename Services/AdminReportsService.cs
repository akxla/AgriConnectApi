using AgriConnectApi.Data;
using AgriConnectApi.DTOs.AdminReports;
using AgriConnectApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services
{
    public class AdminReportsService : IAdminReportsService
    {
        private readonly AppDbContext _context;

        public AdminReportsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AdminReportsDto> GetReportsAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? category)
        {
            var selectedCategory =
                string.IsNullOrWhiteSpace(category)
                    ? "all"
                    : category.Trim().ToLowerInvariant();

            var startDate = fromDate?.Date;
            var endDateExclusive = toDate?.Date.AddDays(1);

            var farmers = _context.Farmers.AsNoTracking();
            var requests = _context.SupplyRequests.AsNoTracking();
            var quotations = _context.Quotations.AsNoTracking();
            var orders = _context.Orders.AsNoTracking();
            var recommendations = _context.Recommendations.AsNoTracking();
            var auditLogs = _context.AdminAuditLogs.AsNoTracking();

            if (startDate.HasValue)
            {
                farmers = farmers.Where(x => x.CreatedAtUtc >= startDate.Value);
                requests = requests.Where(x => x.CreatedAtUtc >= startDate.Value);
                quotations = quotations.Where(x => x.CreatedAt >= startDate.Value);
                orders = orders.Where(x => x.ConfirmedAtUtc >= startDate.Value);
                recommendations = recommendations.Where(x => x.CreatedAt >= startDate.Value);
                auditLogs = auditLogs.Where(x => x.CreatedAtUtc >= startDate.Value);
            }

            if (endDateExclusive.HasValue)
            {
                farmers = farmers.Where(x => x.CreatedAtUtc < endDateExclusive.Value);
                requests = requests.Where(x => x.CreatedAtUtc < endDateExclusive.Value);
                quotations = quotations.Where(x => x.CreatedAt < endDateExclusive.Value);
                orders = orders.Where(x => x.ConfirmedAtUtc < endDateExclusive.Value);
                recommendations = recommendations.Where(x => x.CreatedAt < endDateExclusive.Value);
                auditLogs = auditLogs.Where(x => x.CreatedAtUtc < endDateExclusive.Value);
            }

            var report = new AdminReportsDto
            {
                GeneratedAtUtc = DateTime.UtcNow,
                FromDate = startDate,
                ToDate = toDate?.Date,
                Category = selectedCategory
            };

            if (selectedCategory == "all" || selectedCategory == "farmers")
            {
                report.FarmerReport = new
                {
                    TotalFarmers = await farmers.CountAsync(),
                    ActiveFarmers = await farmers.CountAsync(x => x.IsActive),
                    InactiveFarmers = await farmers.CountAsync(x => !x.IsActive),
                    SupplyRequests = await requests.CountAsync(),
                    RequestsByStatus = await requests
                        .GroupBy(x => x.Status)
                        .Select(g => new { Status = g.Key, Count = g.Count() })
                        .ToListAsync(),
                    RecentFarmers = await farmers
                        .OrderByDescending(x => x.CreatedAtUtc)
                        .Take(10)
                        .Select(x => new
                        {
                            x.Id,
                            x.FullName,
                            x.District,
                            x.IsActive,
                            x.CreatedAtUtc
                        })
                        .ToListAsync()
                };
            }

            if (selectedCategory == "all" || selectedCategory == "supplies")
            {
                report.SupplyReport = new
                {
                    TotalProducts = await _context.Products.CountAsync(),
                    ProductsByCategory = await _context.Products
                        .AsNoTracking()
                        .GroupBy(x => x.Category)
                        .Select(g => new
                        {
                            Category = g.Key,
                            Count = g.Count()
                        })
                        .ToListAsync(),
                    TotalSupplierInventoryRecords =
                        await _context.SupplierInventories.CountAsync(),
                    TotalSuppliersWithInventory =
                        await _context.SupplierInventories
                            .Select(x => x.SupplierID)
                            .Distinct()
                            .CountAsync(),
                    TotalFreeStock = await _context.SupplierInventories
                        .SumAsync(x => (decimal?)x.Free_Stock_Quantity) ?? 0,
                    TotalCommittedStock = await _context.SupplierInventories
                        .SumAsync(x => (decimal?)x.Committed_Quantity) ?? 0,
                    SupplyRequests = await requests.CountAsync()
                };
            }

            if (selectedCategory == "all" || selectedCategory == "quotations")
            {
                report.QuotationReport = new
                {
                    TotalQuotations = await quotations.CountAsync(),
                    ByVerificationStatus = await quotations
                        .GroupBy(x => x.VerificationStatus)
                        .Select(g => new
                        {
                            Status = g.Key,
                            Count = g.Count()
                        })
                        .ToListAsync(),
                    ByOrderSelectionStatus = await quotations
                        .GroupBy(x => x.OrderSelectionStatus)
                        .Select(g => new
                        {
                            Status = g.Key,
                            Count = g.Count()
                        })
                        .ToListAsync(),
                    RecentQuotations = await quotations
                        .OrderByDescending(x => x.CreatedAt)
                        .Take(10)
                        .Select(x => new
                        {
                            x.QuotationID,
                            x.RequestID,
                            x.SupplierID,
                            x.ProductID,
                            x.PricePerUnit,
                            x.StockQuantity,
                            x.VerificationStatus,
                            x.OrderSelectionStatus,
                            x.CreatedAt
                        })
                        .ToListAsync()
                };
            }

            if (selectedCategory == "all" || selectedCategory == "orders")
            {
                report.OrderReport = new
                {
                    TotalOrders = await orders.CountAsync(),
                    TotalAgreedAmount =
                        await orders.SumAsync(x => (decimal?)x.AgreedAmount) ?? 0,
                    ByStatus = await orders
                        .GroupBy(x => x.Status)
                        .Select(g => new
                        {
                            Status = g.Key,
                            Count = g.Count()
                        })
                        .ToListAsync(),
                    RecentOrders = await orders
                        .OrderByDescending(x => x.ConfirmedAtUtc)
                        .Take(10)
                        .Select(x => new
                        {
                            x.Id,
                            x.FarmerId,
                            x.SupplyRequestId,
                            x.AgreedAmount,
                            x.Status,
                            x.ConfirmedAtUtc
                        })
                        .ToListAsync()
                };
            }

            if (selectedCategory == "all" ||
                selectedCategory == "officeractivity")
            {
                report.OfficerActivityReport = new
                {
                    TotalRecommendations = await recommendations.CountAsync(),
                    RecommendationsByStatus = await recommendations
                        .GroupBy(x => x.Status)
                        .Select(g => new
                        {
                            Status = g.Key,
                            Count = g.Count()
                        })
                        .ToListAsync(),
                    RecentRecommendations = await recommendations
                        .OrderByDescending(x => x.CreatedAt)
                        .Take(10)
                        .Select(x => new
                        {
                            x.RecommendationId,
                            x.OfficerId,
                            x.Title,
                            x.Category,
                            x.Status,
                            x.CreatedAt
                        })
                        .ToListAsync(),
                    TotalAdminAuditRecords = await auditLogs.CountAsync(),
                    AuditActions = await auditLogs
                        .GroupBy(x => x.Action)
                        .Select(g => new
                        {
                            Action = g.Key,
                            Count = g.Count()
                        })
                        .ToListAsync(),
                    RecentAuditRecords = await auditLogs
                        .OrderByDescending(x => x.CreatedAtUtc)
                        .Take(10)
                        .Select(x => new
                        {
                            x.AuditLogId,
                            x.Action,
                            x.OfficerId,
                            x.PreviousStatus,
                            x.NewStatus,
                            x.CreatedAtUtc
                        })
                        .ToListAsync()
                };
            }

            return report;
        }
    }
}
