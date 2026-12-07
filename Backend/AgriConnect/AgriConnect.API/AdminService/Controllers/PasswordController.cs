using AdminService.DTOs;
using AdminService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Authorize(Roles = "Admin")]
    public class PasswordController : ControllerBase
    {
        private readonly IAdminAuthService _authService;

        public PasswordController(IAdminAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            string? userIdText = User.FindFirst("sub")?.Value;
            if (!int.TryParse(userIdText, out int adminId) || adminId <= 0)
            {
                return Unauthorized(new { message = "User identity is missing." });
            }

            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                string.IsNullOrWhiteSpace(dto.NewPassword) ||
                string.IsNullOrWhiteSpace(dto.ConfirmPassword))
            {
                return BadRequest(new { message = "All password fields are required." });
            }

            if (dto.NewPassword != dto.ConfirmPassword)
            {
                return BadRequest(new { message = "New password and confirm password do not match." });
            }

            if (dto.CurrentPassword == dto.NewPassword)
            {
                return BadRequest(new { message = "New password must be different from current password." });
            }

            var result = await _authService.ChangePasswordAsync(adminId, dto);
            return StatusCode(result.StatusCode, result.Payload);
        }
    }
}