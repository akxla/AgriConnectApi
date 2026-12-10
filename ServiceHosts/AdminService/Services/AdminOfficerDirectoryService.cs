
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AgriConnectApi.DTOs.Admin;
using AgriConnectApi.IServices;

namespace AgriConnectApi.Services
{
    public class AdminOfficerDirectoryService
        : IAdminOfficerDirectoryService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AdminOfficerDirectoryService> _logger;

        public AdminOfficerDirectoryService(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor,
            ILogger<AdminOfficerDirectoryService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<List<AdminOfficerDto>> GetAllOfficersAsync()
        {
            var cancellationToken = GetCancellationToken();

            using var request = CreateRequest(
                HttpMethod.Get,
                "api/internal/admin/officers");

            var client = _httpClientFactory.CreateClient(
                "OfficerService");

            using var response = await client.SendAsync(
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var officers = await response.Content
                .ReadFromJsonAsync<List<AdminOfficerDto>>(
                    cancellationToken: cancellationToken);

            if (officers == null)
            {
                throw new InvalidOperationException(
                    "OfficerService returned an empty directory response.");
            }

            _logger.LogInformation(
                "Retrieved {OfficerCount} officers from OfficerService.",
                officers.Count);

            return officers;
        }

        public async Task<AdminOfficerDto?> GetOfficerByIdAsync(
            int officerId)
        {
            if (officerId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(officerId),
                    "Officer ID must be greater than zero.");
            }

            var cancellationToken = GetCancellationToken();

            using var request = CreateRequest(
                HttpMethod.Get,
                $"api/internal/admin/officers/{officerId}");

            var client = _httpClientFactory.CreateClient(
                "OfficerService");

            using var response = await client.SendAsync(
                request,
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogInformation(
                    "Officer {OfficerId} was not found.",
                    officerId);

                return null;
            }

            response.EnsureSuccessStatusCode();

            var officer = await response.Content
                .ReadFromJsonAsync<AdminOfficerDto>(
                    cancellationToken: cancellationToken);

            if (officer == null)
            {
                throw new InvalidOperationException(
                    "OfficerService returned an empty officer response.");
            }

            return officer;
        }

        private CancellationToken GetCancellationToken()
        {
            var context = _httpContextAccessor.HttpContext;

            if (context == null)
            {
                throw new InvalidOperationException(
                    "An active HTTP request is required.");
            }

            return context.RequestAborted;
        }

        private HttpRequestMessage CreateRequest(
            HttpMethod method,
            string path)
        {
            var context = _httpContextAccessor.HttpContext;

            if (context?.User.Identity?.IsAuthenticated != true ||
                !context.User.IsInRole("Admin"))
            {
                throw new UnauthorizedAccessException(
                    "Administrator authentication is required.");
            }

            var authorization = context.Request
                .Headers.Authorization.ToString();

            if (!AuthenticationHeaderValue.TryParse(
                    authorization,
                    out var bearerHeader) ||
                !string.Equals(
                    bearerHeader.Scheme,
                    "Bearer",
                    StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(bearerHeader.Parameter))
            {
                throw new UnauthorizedAccessException(
                    "A valid Bearer token is required.");
            }

            var request = new HttpRequestMessage(
                method,
                path);

            request.Headers.Authorization = bearerHeader;

            return request;
        }
    }
}
