using AdminService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize(Roles = "Farmer,Supplier,Officer,Admin")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        private (int? UserId, string? Role) GetUserIdentity()
        {
            string? idText = User.FindFirst("sub")?.Value;
            string? role = User.FindFirst("role")?.Value;

            if (int.TryParse(idText, out int userId) && userId > 0 && !string.IsNullOrWhiteSpace(role))
            {
                return (userId, role);
            }

            return (null, null);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyNotifications([FromQuery] int? limit = null)
        {
            if (limit.HasValue && (limit.Value < 1 || limit.Value > 100))
            {
                return BadRequest(new
                {
                    message = "Limit must be between 1 and 100."
                });
            }

            var (userId, role) = GetUserIdentity();
            if (!userId.HasValue || string.IsNullOrWhiteSpace(role))
            {
                return Unauthorized(new { message = "User identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var notifications = await _notificationService.GetMyNotificationsAsync(userId.Value, role, limit, token);
            return Ok(notifications);
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var (userId, role) = GetUserIdentity();
            if (!userId.HasValue || string.IsNullOrWhiteSpace(role))
            {
                return Unauthorized(new { message = "User identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var count = await _notificationService.GetUnreadCountAsync(userId.Value, role, token);
            return Ok(count);
        }

        [HttpPatch("mark-read")]
        public async Task<IActionResult> MarkNotificationsRead()
        {
            var (userId, role) = GetUserIdentity();
            if (!userId.HasValue || string.IsNullOrWhiteSpace(role))
            {
                return Unauthorized(new { message = "User identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var count = await _notificationService.MarkNotificationsReadAsync(userId.Value, role, token);
            return Ok(count);
        }
    }
}