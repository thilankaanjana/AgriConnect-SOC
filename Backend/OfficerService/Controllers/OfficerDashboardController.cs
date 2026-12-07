using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerService.Services;

namespace OfficerService.Controllers
{
    [ApiController]
    [Route("api/officer-dashboard")]
    [Authorize(Roles = "Officer")]
    public class OfficerDashboardController : ControllerBase
    {
        private readonly IOfficerDashboardService _dashboardService;

        public OfficerDashboardController(IOfficerDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (!int.TryParse(idText, out int officerId) || officerId <= 0)
            {
                return Unauthorized(new
                {
                    message = "Officer identity is missing."
                });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var dashboard = await _dashboardService.GetDashboardAsync(officerId, token);
            return Ok(dashboard);
        }
    }
}