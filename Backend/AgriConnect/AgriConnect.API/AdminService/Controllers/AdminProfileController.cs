using AdminService.DTOs;
using AdminService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    [ApiController]
    [Route("api/admin/me")]
    [Authorize(Roles = "Admin")]
    public class AdminProfileController : ControllerBase
    {
        private readonly IAdminProfileService _profileService;

        public AdminProfileController(IAdminProfileService profileService)
        {
            _profileService = profileService;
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
        public async Task<IActionResult> GetMyProfile()
        {
            int? adminId = GetAdminId();
            if (!adminId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Admin identity is missing."
                });
            }

            var profile = await _profileService.GetMyProfileAsync(adminId.Value);
            if (profile == null)
            {
                return NotFound(new
                {
                    message = "Active administrator profile not found."
                });
            }

            return Ok(profile);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateAdminProfileDto dto)
        {
            int? adminId = GetAdminId();
            if (!adminId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Admin identity is missing."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Contact) ||
                string.IsNullOrWhiteSpace(dto.District))
            {
                return BadRequest(new
                {
                    message = "Name, Contact and District are required."
                });
            }

            var result = await _profileService.UpdateMyProfileAsync(adminId.Value, dto);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return Ok(new
            {
                message = result.Message,
                profile = result.Data
            });
        }
    }
}