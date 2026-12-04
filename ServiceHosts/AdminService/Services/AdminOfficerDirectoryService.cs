
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AgriConnectApi.DTOs.Admin;
using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Http;

namespace AgriConnectApi.Services
{
    public class AdminOfficerDirectoryService
        : IAdminOfficerDirectoryService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminOfficerDirectoryService(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<AdminOfficerDto>> GetAllOfficersAsync()
        {
            using var request = CreateRequest(
                HttpMethod.Get,
                "api/internal/admin/officers");

            var client = _httpClientFactory.CreateClient("OfficerService");

            using var response = await client.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var officers = await response.Content
                .ReadFromJsonAsync<List<AdminOfficerDto>>();

            return officers ?? new List<AdminOfficerDto>();
        }

        public async Task<AdminOfficerDto?> GetOfficerByIdAsync(
            int officerId)
        {
            using var request = CreateRequest(
                HttpMethod.Get,
                $"api/internal/admin/officers/{officerId}");

            var client = _httpClientFactory.CreateClient("OfficerService");

            using var response = await client.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<AdminOfficerDto>();
        }

        private HttpRequestMessage CreateRequest(
            HttpMethod method,
            string path)
        {
            var token = _httpContextAccessor
                .HttpContext?
                .Request
                .Headers
                .Authorization
                .ToString();

            if (string.IsNullOrWhiteSpace(token) ||
                !token.StartsWith(
                    "Bearer ",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Bearer token is required.");
            }

            var request = new HttpRequestMessage(method, path);

            request.Headers.Authorization =
                AuthenticationHeaderValue.Parse(token);

            return request;
        }
    }
}
