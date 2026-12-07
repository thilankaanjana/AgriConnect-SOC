using AdminService.DTOs;
using AdminService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserManagementService _userService;

        public UsersController(IUserManagementService userService)
        {
            _userService = userService;
        }

        private int? GetAdminId()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (int.TryParse(idText, out int id) && id > 0)
            {
                return id;
            }
            return null;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] string? role = null)
        {
            if (!string.IsNullOrWhiteSpace(role) &&
                role != "Farmer" &&
                role != "Supplier" &&
                role != "Officer" &&
                role != "Admin" &&
                role != "Pending")
            {
                return BadRequest(new
                {
                    message = "Invalid user filter."
                });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var users = await _userService.GetUsersAsync(role, token);
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateAdminUserDto dto)
        {
            int? adminId = GetAdminId();
            if (!adminId.HasValue)
            {
                return Unauthorized(new { message = "Admin identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _userService.CreateUserAsync(adminId.Value, dto, token);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return StatusCode(201, new
            {
                message = result.Message,
                user = result.Data
            });
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] UpdateUserStatusDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid user ID." });
            }

            int? currentAdminId = GetAdminId();
            if (!currentAdminId.HasValue)
            {
                return Unauthorized(new { message = "Admin identity is invalid." });
            }

            if (currentAdminId.Value == id)
            {
                return BadRequest(new
                {
                    message = "You cannot change your own account status."
                });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _userService.UpdateUserStatusAsync(currentAdminId.Value, id, dto, token);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return Ok(new
            {
                message = result.Message,
                user = result.Data
            });
        }
    }
}