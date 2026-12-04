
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

        public AdminOfficerManagementService(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor,
            AdminDbContext adminDbContext)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _adminDbContext = adminDbContext;
        }

        public async Task<AdminOfficerDto?> UpdateOfficerStatusAsync(
            int officerId,
            bool isActive)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            var authorization = httpContext?
                .Request
                .Headers
                .Authorization
                .ToString();

            if (string.IsNullOrWhiteSpace(authorization) ||
                !authorization.StartsWith(
                    "Bearer ",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Bearer token is required.");
            }

            var adminUserId = httpContext?.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? httpContext?.User.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(adminUserId))
            {
                throw new UnauthorizedAccessException(
                    "Admin user identity is required.");
            }

            var client = _httpClientFactory.CreateClient(
                "OfficerService");

            using var getRequest = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/internal/admin/officers/{officerId}");

            getRequest.Headers.Authorization =
                AuthenticationHeaderValue.Parse(authorization);

            using var getResponse = await client.SendAsync(getRequest);

            if (getResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            getResponse.EnsureSuccessStatusCode();

            var existingOfficer = await getResponse.Content
                .ReadFromJsonAsync<AdminOfficerDto>();

            if (existingOfficer == null)
            {
                throw new InvalidOperationException(
                    "Officer Service returned an empty response.");
            }

            using var patchRequest = new HttpRequestMessage(
                HttpMethod.Patch,
                $"api/internal/admin/officers/{officerId}/status");

            patchRequest.Headers.Authorization =
                AuthenticationHeaderValue.Parse(authorization);

            patchRequest.Content = JsonContent.Create(new
            {
                IsActive = isActive
            });

            using var patchResponse =
                await client.SendAsync(patchRequest);

            if (patchResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            patchResponse.EnsureSuccessStatusCode();

            var updatedOfficer = await patchResponse.Content
                .ReadFromJsonAsync<AdminOfficerDto>();

            if (updatedOfficer == null)
            {
                throw new InvalidOperationException(
                    "Officer Service returned an empty update response.");
            }

            if (existingOfficer.IsActive != updatedOfficer.IsActive)
            {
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

                await _adminDbContext.SaveChangesAsync();
            }

            return updatedOfficer;
        }
    }
}
