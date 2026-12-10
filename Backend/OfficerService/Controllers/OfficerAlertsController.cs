using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;

namespace OfficerService.Controllers
{
    // Farmer / Supplier actions notify every active officer of that district.
    [ApiController]
    [Route("api/notifications")]
    public class OfficerAlertsController : ControllerBase
    {
        private readonly OfficerDbContext _context;
        public OfficerAlertsController(OfficerDbContext context) { _context = context; }

        public class AlertDto
        {
            public string District { get; set; } = "";
            public string Title { get; set; } = "";
            public string Message { get; set; } = "";
            public string? Link { get; set; }
        }

        [HttpPost("district")]
        [Authorize(Roles = "Farmer,Supplier")]
        public async Task<IActionResult> Alert([FromBody] AlertDto dto)
        {
            var officers = await _context.Officers
                .Where(o => o.District == dto.District && o.AccountStatus == "Active").ToListAsync();
            foreach (var o in officers)
            {
                _context.OfficerNotifications.Add(new OfficerNotification
                {
                    OfficerId = o.OfficerId,
                    Title = dto.Title,
                    Message = dto.Message,
                    Link = dto.Link ?? "~/Officer/Verifications.aspx",
                    ReferenceType = "Verification",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();
            return Ok(new { notified = officers.Count });
        }
    }
}
