using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerService.Services;

namespace OfficerService.Controllers
{
    [ApiController]
    [Route("api/compliance")]
    [Authorize(Roles = "Officer")]
    public class ComplianceController : ControllerBase
    {
        private readonly IComplianceService _complianceService;

        public ComplianceController(IComplianceService complianceService)
        {
            _complianceService = complianceService;
        }

        private int? GetOfficerId()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (int.TryParse(idText, out int id) && id > 0)
            {
                return id;
            }
            return null;
        }

        [HttpGet]
        public async Task<IActionResult> GetComplianceDashboard()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var dashboard = await _complianceService.GetComplianceDashboardAsync(officerId.Value, token);
            return Ok(dashboard);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetComplianceSummary()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var summary = await _complianceService.GetComplianceSummaryAsync(officerId.Value, token);
            return Ok(summary);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetVerificationHistory()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            var history = await _complianceService.GetVerificationHistoryAsync(officerId.Value);
            return Ok(history);
        }

        [HttpGet("suppliers")]
        public async Task<IActionResult> GetSupplierCompliance()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var suppliers = await _complianceService.GetSupplierComplianceAsync(officerId.Value, token);
            return Ok(suppliers);
        }
    }
}