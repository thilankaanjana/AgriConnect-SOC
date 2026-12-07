using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.DTOs;
using OfficerService.Services;

namespace OfficerService.Controllers
{
    [ApiController]
    [Route("api/officers")]
    public class OfficersController : ControllerBase
    {
        private readonly OfficerDbContext _context;
        private readonly IOfficerProfileService _profileService;

        public OfficersController(OfficerDbContext context, IOfficerProfileService profileService)
        {
            _context = context;
            _profileService = profileService;
        }

        private int? GetOfficerId()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (int.TryParse(idText, out int id) && id > 0)
            {
                return id;
            }
            return null;
        }

        [HttpPost("validate-create")]
        [Authorize(Roles = "Admin")]
        public IActionResult ValidateOfficer([FromBody] RegisterOfficerDto dto)
        {
            return Ok(new
            {
                message = "Officer account fields are valid.",
                validationPassed = true,
                accountCreated = false,
                savedToDatabase = false
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateOfficer([FromBody] RegisterOfficerDto dto)
        {
            var result = await _profileService.CreateOfficerAsync(dto);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return StatusCode(201, new
            {
                message = result.Message,
                officer = result.Data
            });
        }

        [HttpGet("me")]
        [Authorize(Roles = "Officer")]
        public async Task<IActionResult> GetMyProfile()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Officer identity is missing."
                });
            }

            var profile = await _profileService.GetMyProfileAsync(officerId.Value);
            if (profile == null)
            {
                return NotFound(new
                {
                    message = "Officer profile not found."
                });
            }

            return Ok(profile);
        }

        [HttpPut("me")]
        [Authorize(Roles = "Officer")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateOfficerProfileDto dto)
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Officer identity is missing."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Contact) ||
                string.IsNullOrWhiteSpace(dto.Address) ||
                string.IsNullOrWhiteSpace(dto.District))
            {
                return BadRequest(new
                {
                    message = "Name, Contact, Address and District are required."
                });
            }

            var result = await _profileService.UpdateMyProfileAsync(officerId.Value, dto);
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

        // GET: api/officers (Used by AdminService)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOfficers()
        {
            var officers = await _context.Officers
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new
                {
                    id = o.OfficerId,
                    name = (o.FirstName + " " + (o.LastName ?? "")).Trim(),
                    email = o.Email,
                    contact = o.ContactNo,
                    district = o.District,
                    status = o.AccountStatus
                })
                .ToListAsync();

            return Ok(officers);
        }

        // PATCH: api/officers/{id}/status (Used by AdminService)
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOfficerStatus(int id, [FromBody] UpdateStatusRequest dto)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == id);
            if (officer == null)
            {
                return NotFound(new { message = "Officer not found." });
            }

            officer.AccountStatus = dto.Status.Trim();
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Officer status updated to {officer.AccountStatus}."
            });
        }

        public class UpdateStatusRequest
        {
            public string Status { get; set; } = string.Empty;
        }
    }
}