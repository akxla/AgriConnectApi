
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using AgriConnectApi.Data;
using AgriConnectApi.DTOs.Admin;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;

namespace AgriConnectApi.Services
{
    public class AdminOfficerManagementService
        : IAdminOfficerManagementService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AdminDbContext _adminDbContext;
        private readonly ILogger<AdminOfficerManagementService> _logger;

        public AdminOfficerManagementService(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor,
            AdminDbContext adminDbContext,
            ILogger<AdminOfficerManagementService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _adminDbContext = adminDbContext;
            _logger = logger;
        }

        public async Task<AdminOfficerDto?> UpdateOfficerStatusAsync(
            int officerId,
            bool isActive)
        {
            if (officerId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(officerId),
                    "Officer ID must be greater than zero.");
            }

            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext?.User.Identity?.IsAuthenticated != true ||
                !httpContext.User.IsInRole("Admin"))
            {
                throw new UnauthorizedAccessException(
                    "An authenticated administrator is required.");
            }

            var authorization = httpContext.Request
                .Headers.Authorization.ToString();

            if (!AuthenticationHeaderValue.TryParse(
                    authorization, out var bearerHeader) ||
                !string.Equals(
                    bearerHeader.Scheme,
                    "Bearer",
                    StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(bearerHeader.Parameter))
            {
                throw new UnauthorizedAccessException(
                    "A valid Bearer authorization header is required.");
            }

            var adminUserId = httpContext.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? httpContext.User.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(adminUserId))
            {
                throw new UnauthorizedAccessException(
                    "Admin user identity is required.");
            }

            var cancellationToken =
                httpContext.RequestAborted;

            var client = _httpClientFactory.CreateClient(
                "OfficerService");

            using var getRequest = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/internal/admin/officers/{officerId}");

            getRequest.Headers.Authorization = bearerHeader;

            using var getResponse = await client.SendAsync(
                getRequest,
                cancellationToken);

            if (getResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            getResponse.EnsureSuccessStatusCode();

            var existingOfficer = await getResponse.Content
                .ReadFromJsonAsync<AdminOfficerDto>(
                    cancellationToken: cancellationToken);

            if (existingOfficer == null)
            {
                throw new InvalidOperationException(
                    "Officer Service returned an empty response.");
            }

            if (existingOfficer.IsActive == isActive)
            {
                return existingOfficer;
            }

            using var patchRequest = new HttpRequestMessage(
                HttpMethod.Patch,
                $"api/internal/admin/officers/{officerId}/status");

            patchRequest.Headers.Authorization = bearerHeader;

            patchRequest.Content = JsonContent.Create(new
            {
                IsActive = isActive
            });

            using var patchResponse = await client.SendAsync(
                patchRequest,
                cancellationToken);

            if (patchResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            patchResponse.EnsureSuccessStatusCode();

            var updatedOfficer = await patchResponse.Content
                .ReadFromJsonAsync<AdminOfficerDto>(
                    cancellationToken: cancellationToken);

            if (updatedOfficer == null)
            {
                throw new InvalidOperationException(
                    "Officer Service returned an empty update response.");
            }

            if (updatedOfficer.IsActive != isActive)
            {
                throw new InvalidOperationException(
                    "Officer Service did not return the requested status.");
            }

            var auditLog = new AdminAuditLog
            {
                Action = "OfficerStatusChanged",
                AdminUserId = adminUserId,
                OfficerId = officerId,
                PreviousStatus = existingOfficer.IsActive,
                NewStatus = updatedOfficer.IsActive,
                CreatedAtUtc = DateTime.UtcNow
            };

            _adminDbContext.AdminAuditLogs.Add(auditLog);

            try
            {
                await _adminDbContext.SaveChangesAsync(
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Audit logging failed after officer {OfficerId} " +
                    "status update. Reconciliation is required.",
                    officerId);

                throw;
            }

            _logger.LogInformation(
                "Officer {OfficerId} status updated by admin {AdminUserId}.",
                officerId,
                adminUserId);

            return updatedOfficer;
        }
    }
}
