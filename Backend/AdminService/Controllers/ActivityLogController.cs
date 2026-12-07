using AdminService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    [ApiController]
    [Route("api/admin/activity-log")]
    [Authorize(Roles = "Admin")]
    public class ActivityLogController : ControllerBase
    {
        private readonly IActivityLogService _activityLogService;

        public ActivityLogController(IActivityLogService activityLogService)
        {
            _activityLogService = activityLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetActivityLog(
            [FromQuery] string? role = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 25)
        {
            if (!string.IsNullOrWhiteSpace(role) &&
                role != "Farmer" &&
                role != "Supplier" &&
                role != "Agriculture Officer" &&
                role != "Administrator")
            {
                return BadRequest(new
                {
                    message = "Invalid activity role filter."
                });
            }

            if (page < 1)
            {
                return BadRequest(new
                {
                    message = "Page must be 1 or greater."
                });
            }

            if (pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new
                {
                    message = "Page size must be between 1 and 100."
                });
            }

            var result = await _activityLogService.GetActivityLogAsync(role, page, pageSize);
            return Ok(result);
        }

        [HttpGet("recent")]
        public async Task<IActionResult> GetRecentActivities([FromQuery] int limit = 8)
        {
            if (limit < 1 || limit > 100)
            {
                return BadRequest(new
                {
                    message = "Limit must be between 1 and 100."
                });
            }

            var activities = await _activityLogService.GetRecentActivitiesAsync(limit);
            return Ok(activities);
        }
    }
}