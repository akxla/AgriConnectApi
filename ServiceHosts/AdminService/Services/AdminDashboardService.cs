
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AgriConnectApi.DTOs.AdminDashboard;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Http;

namespace AgriConnectApi.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminDashboardService(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AdminDashboardDto> GetDashboardAsync()
        {
            var client = _httpClientFactory.CreateClient("OfficerService");

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/internal/admin/dashboard");

            var authorization = _httpContextAccessor
                .HttpContext?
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

            request.Headers.Authorization =
                AuthenticationHeaderValue.Parse(authorization);

            using var response = await client.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var dashboard = await response.Content
                .ReadFromJsonAsync<AdminDashboardDto>();

            if (dashboard == null)
            {
                throw new InvalidOperationException(
                    "Officer Service returned an empty dashboard response.");
            }

            return dashboard;
        }
    }
}
