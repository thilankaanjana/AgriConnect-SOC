using AdminService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    [ApiController]
    [Route("api/admin/analytics")]
    [Authorize(Roles = "Admin")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        private string? GetBearerToken()
        {
            return Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        }

        [HttpGet]
        public async Task<IActionResult> GetAnalytics()
        {
            var analytics = await _analyticsService.GetAnalyticsAsync(GetBearerToken());
            return Ok(analytics);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var summary = await _analyticsService.GetSummaryAsync(GetBearerToken());
            return Ok(summary);
        }

        [HttpGet("users-by-role")]
        public async Task<IActionResult> GetUsersByRole()
        {
            var data = await _analyticsService.GetUsersByRoleAsync(GetBearerToken());
            return Ok(data);
        }

        [HttpGet("requests-by-status")]
        public async Task<IActionResult> GetRequestsByStatus()
        {
            var data = await _analyticsService.GetRequestsByStatusAsync(GetBearerToken());
            return Ok(data);
        }

        [HttpGet("quotations-by-status")]
        public async Task<IActionResult> GetQuotationsByStatus()
        {
            var data = await _analyticsService.GetQuotationsByStatusAsync(GetBearerToken());
            return Ok(data);
        }

        [HttpGet("deliveries")]
        public async Task<IActionResult> GetDeliveries()
        {
            var data = await _analyticsService.GetDeliveriesAsync(GetBearerToken());
            return Ok(data);
        }

        [HttpGet("requests-by-district")]
        public async Task<IActionResult> GetRequestsByDistrict()
        {
            var data = await _analyticsService.GetRequestsByDistrictAsync(GetBearerToken());
            return Ok(data);
        }

        [HttpGet("marketplace")]
        public async Task<IActionResult> GetMarketplaceAnalytics()
        {
            var data = await _analyticsService.GetMarketplaceAnalyticsAsync(GetBearerToken());
            return Ok(data);
        }
    }
}