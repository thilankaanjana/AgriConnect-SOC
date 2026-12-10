using AdminService.Data;
using AdminService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    // The UI posts one line here after each successful action, so the Admin "Activity log" shows it.
    [ApiController]
    [Route("api/activity")]
    [Authorize(Roles = "Farmer,Supplier,Officer,Admin")]
    public class ActivityRecordController : ControllerBase
    {
        private readonly AdminDbContext _context;
        public ActivityRecordController(AdminDbContext context) { _context = context; }

        public class ActivityDto { public string Action { get; set; } = ""; }

        [HttpPost]
        public async Task<IActionResult> Record([FromBody] ActivityDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Action)) return BadRequest(new { message = "Action is required." });
            int.TryParse(User.FindFirst("sub")?.Value, out int uid);
            string role = User.IsInRole("Officer") ? "Officer" : User.IsInRole("Admin") ? "Admin"
                        : User.IsInRole("Supplier") ? "Supplier" : "Farmer";
            _context.Auditlogs.Add(new Auditlog
            {
                UserId = uid,
                ActorName = User.FindFirst("name")?.Value ?? role,
                UserRole = role,
                ActionType = dto.Action.Length > 100 ? dto.Action.Substring(0, 100) : dto.Action,
                Timestamp = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return Ok(new { recorded = true });
        }
    }
}
