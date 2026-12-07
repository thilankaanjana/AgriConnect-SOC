using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierService.Services;

namespace SupplierService.Controllers
{
    [ApiController]
    [Route("api/supplier-dashboard")]
    [Authorize(Roles = "Supplier")]
    public class SupplierDashboardController : ControllerBase
    {
        private readonly ISupplierDashboardService _dashboardService;

        public SupplierDashboardController(ISupplierDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (!int.TryParse(idText, out int supplierId) || supplierId <= 0)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var dashboard = await _dashboardService.GetDashboardAsync(supplierId, token);
            return Ok(dashboard);
        }
    }
}