
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AgriConnectApi.DTOs.AdminDashboard;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AdminDashboardService> _logger;

        public AdminDashboardService(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor,
            ILogger<AdminDashboardService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<AdminDashboardDto> GetDashboardAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;

            // Verify administrator authentication.
            if (httpContext?.User.Identity?.IsAuthenticated != true ||
                !httpContext.User.IsInRole("Admin"))
            {
                throw new UnauthorizedAccessException(
                    "Administrator authentication is required.");
            }

            // Retrieve and validate the Bearer header.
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
                    "A valid Bearer token is required.");
            }

            var cancellationToken = httpContext.RequestAborted;

            var client = _httpClientFactory.CreateClient(
                "OfficerService");

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/internal/admin/dashboard");

            request.Headers.Authorization = bearerHeader;

            _logger.LogInformation(
                "Requesting dashboard statistics from OfficerService.");

            using var response = await client.SendAsync(
                request,
                cancellationToken);

            // Reject unsuccessful downstream responses.
            response.EnsureSuccessStatusCode();

            var dashboard = await response.Content
                .ReadFromJsonAsync<AdminDashboardDto>(
                    cancellationToken: cancellationToken);

            if (dashboard == null)
            {
                throw new InvalidOperationException(
                    "OfficerService returned an empty dashboard response.");
            }

            // Log successful retrieval.
            _logger.LogInformation(
                "Admin dashboard retrieved successfully.");

            return dashboard;
        }
    }
}
