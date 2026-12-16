using AgriConnectApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/admin/reports")]
    [Authorize(Roles = "Admin")]
    public class AdminReportsController : ControllerBase
    {
        private readonly IAdminReportsService _service;

        public AdminReportsController(IAdminReportsService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetReports(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] string? category = "all")
        {
            if (fromDate.HasValue && toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest(new
                {
                    message = "From date cannot be later than To date."
                });
            }

            var reports = await _service.GetReportsAsync(
                fromDate, toDate, category);

            return Ok(reports);
        }
    }
}
