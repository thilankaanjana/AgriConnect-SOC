using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.Models;

namespace SupplierService.Controllers
{
    // When an officer approves a supply request, every active supplier of that district is notified.
    [ApiController]
    [Route("api/notifications")]
    public class SupplierAlertsController : ControllerBase
    {
        private readonly SupplierDbContext _context;
        public SupplierAlertsController(SupplierDbContext context) { _context = context; }

        public class AlertDto
        {
            public string District { get; set; } = "";
            public string Title { get; set; } = "";
            public string Message { get; set; } = "";
            public string? Link { get; set; }
        }

        [HttpPost("district")]
        [Authorize(Roles = "Officer")]
        public async Task<IActionResult> Alert([FromBody] AlertDto dto)
        {
            var suppliers = await _context.Suppliers
                .Where(s => s.District == dto.District && s.AccountStatus == "Active").ToListAsync();
            foreach (var s in suppliers)
            {
                _context.SupplierNotifications.Add(new SupplierNotification
                {
                    SupplierId = s.SupplierId,
                    Title = dto.Title,
                    Message = dto.Message,
                    Link = dto.Link ?? "~/Supplier/SupplyRequests.aspx",
                    ReferenceType = "SupplyRequest",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();
            return Ok(new { notified = suppliers.Count });
        }
    }
}
