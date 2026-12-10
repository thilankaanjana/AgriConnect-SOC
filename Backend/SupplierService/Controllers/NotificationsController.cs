using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;

namespace SupplierService.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize(Roles = "Supplier")]
    public class NotificationsController : ControllerBase
    {
        private readonly SupplierDbContext _context;
        public NotificationsController(SupplierDbContext context) { _context = context; }

        private int UserId() { return int.TryParse(User.FindFirst("sub")?.Value, out int id) ? id : 0; }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? limit = null)
        {
            int uid = UserId();
            var q = _context.SupplierNotifications.Where(n => n.SupplierId == uid).OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.NotificationId);
            var list = limit.HasValue ? await q.Take(limit.Value).ToListAsync() : await q.ToListAsync();
            return Ok(list.Select(n => new
            {
                id = n.NotificationId,
                text = string.IsNullOrWhiteSpace(n.Title) ? n.Message : n.Title + ": " + n.Message,
                link = n.Link ?? "",
                created = n.CreatedAt,
                read = n.IsRead
            }));
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> Count()
        {
            int uid = UserId();
            return Ok(new { unreadCount = await _context.SupplierNotifications.CountAsync(n => n.SupplierId == uid && !n.IsRead) });
        }

        [HttpPatch("mark-read")]
        public async Task<IActionResult> MarkRead()
        {
            int uid = UserId();
            var items = await _context.SupplierNotifications.Where(n => n.SupplierId == uid && !n.IsRead).ToListAsync();
            foreach (var n in items) n.IsRead = true;
            await _context.SaveChangesAsync();
            return Ok(new { unreadCount = 0 });
        }
    }
}
