using AdminService.Data;
using AdminService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Controllers
{
    [ApiController]
    public class AdminAlertsController : ControllerBase
    {
        private readonly AdminDbContext _context;
        public AdminAlertsController(AdminDbContext context) { _context = context; }

        public class HealthItemDto
        {
            public string ServiceName { get; set; } = "";   // FarmerService, SupplierService, OfficerService, AdminService
            public bool Online { get; set; }
            public int ResponseMs { get; set; }
            public int HttpStatus { get; set; }
            public string? Error { get; set; }
        }

        // The System Monitor page posts its result here; one row per service goes into service_health_log.
        [HttpPost("api/health-check")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SaveHealth([FromBody] List<HealthItemDto> items)
        {
            if (items == null || items.Count == 0) return BadRequest(new { message = "No results." });
            var admins = await _context.Admins.Select(a => a.AdminId).ToListAsync();
            int saved = 0;
            foreach (var i in items)
            {
                var svc = await _context.ServiceRegistries.FirstOrDefaultAsync(s => s.ServiceName == i.ServiceName);
                if (svc == null) continue;
                _context.ServiceHealthLogs.Add(new ServiceHealthLog
                {
                    ServiceId = svc.ServiceId,
                    Status = i.Online ? "Online" : "Offline",
                    ResponseTimeMs = i.ResponseMs,
                    HttpStatusCode = i.HttpStatus == 0 ? (int?)null : i.HttpStatus,
                    ErrorMessage = i.Online ? null : (i.Error ?? "No answer"),
                    CheckedAt = DateTime.UtcNow
                });
                saved++;
                if (!i.Online)
                {
                    string title = i.ServiceName + " is offline";
                    DateTime since = DateTime.UtcNow.AddMinutes(-10);
                    foreach (int aid in admins)
                    {
                        bool recent = await _context.AdminNotifications.AnyAsync(n => n.AdminId == aid && n.Title == title && n.CreatedAt > since);
                        if (recent) continue;
                        _context.AdminNotifications.Add(new AdminNotification
                        {
                            AdminId = aid,
                            Title = title,
                            Message = i.ServiceName + " did not answer the health check. Open System Monitor for details.",
                            Link = "~/Admin/SystemMonitor.aspx",
                            ReferenceType = "Service",
                            ReferenceId = svc.ServiceId,
                            IsRead = false,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }
            await _context.SaveChangesAsync();
            return Ok(new { saved });
        }

        public class RegistrationDto { public string Role { get; set; } = ""; public string Name { get; set; } = ""; }

        // Called by the UI after a new Farmer/Supplier registers, so every admin sees an approval request.
        [HttpPost("api/notifications/new-registration")]
        [AllowAnonymous]
        public async Task<IActionResult> NewRegistration([FromBody] RegistrationDto d)
        {
            string role = d.Role == "Supplier" ? "Supplier" : "Farmer";
            string name = string.IsNullOrWhiteSpace(d.Name) ? "A new user" : d.Name.Trim();
            if (name.Length > 80) name = name.Substring(0, 80);
            var admins = await _context.Admins.Select(a => a.AdminId).ToListAsync();
            foreach (int aid in admins)
                _context.AdminNotifications.Add(new AdminNotification
                {
                    AdminId = aid,
                    Title = "New " + role + " registration",
                    Message = name + " registered as a " + role + " and is waiting for approval.",
                    Link = "~/Admin/Users.aspx",
                    ReferenceType = "User",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            await _context.SaveChangesAsync();
            return Ok(new { notified = admins.Count });
        }
    }
}
