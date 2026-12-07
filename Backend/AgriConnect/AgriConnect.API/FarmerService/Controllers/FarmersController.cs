using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    [ApiController]
    [Route("api/farmers")]
    public class FarmersController : ControllerBase
    {
        private readonly FarmerDbContext _context;
        private readonly IFarmerAuthService _authService;

        public FarmersController(FarmerDbContext context, IFarmerAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        private int? GetFarmerId()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (int.TryParse(idText, out int id) && id > 0)
            {
                return id;
            }
            return null;
        }

        // POST: api/farmers/validate-registration
        [HttpPost("validate-registration")]
        [AllowAnonymous]
        public IActionResult ValidateRegistration([FromBody] RegisterFarmerDto dto)
        {
            return Ok(new
            {
                message = "Farmer registration data is valid.",
                validationPassed = true
            });
        }

        // POST: api/farmers/register
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterFarmer([FromBody] RegisterFarmerDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            return StatusCode(result.StatusCode, result.Payload);
        }

        // GET: api/farmers/me
        [HttpGet("me")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> GetMyProfile()
        {
            int? farmerId = GetFarmerId();
            if (!farmerId.HasValue)
            {
                return Unauthorized(new { message = "Farmer identity is missing." });
            }

            var farmer = await _context.Farmers.FirstOrDefaultAsync(f => f.FarmerId == farmerId.Value);
            if (farmer == null)
            {
                return NotFound(new { message = "Farmer profile not found." });
            }

            return Ok(new
            {
                id = farmer.FarmerId.ToString(),
                name = $"{farmer.FirstName} {farmer.LastName}".Trim(),
                email = farmer.Email ?? string.Empty,
                contact = farmer.ContactNo,
                address = farmer.AddressLine1,
                district = farmer.District,
                role = "Farmer",
                status = farmer.AccountStatus
            });
        }

        // PUT: api/farmers/me
        [HttpPut("me")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateFarmerProfileDto dto)
        {
            int? farmerId = GetFarmerId();
            if (!farmerId.HasValue)
            {
                return Unauthorized(new { message = "Farmer identity is missing." });
            }

            var farmer = await _context.Farmers.FirstOrDefaultAsync(f => f.FarmerId == farmerId.Value);
            if (farmer == null)
            {
                return NotFound(new { message = "Farmer profile not found." });
            }

            var parts = dto.Name.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            farmer.FirstName = parts.Length > 0 ? parts[0] : "Farmer";
            farmer.LastName = parts.Length > 1 ? parts[1] : null;
            farmer.ContactNo = dto.Contact.Trim();
            farmer.AddressLine1 = dto.Address.Trim();
            farmer.District = dto.District.Trim();

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Farmer profile updated successfully.",
                profile = new
                {
                    id = farmer.FarmerId.ToString(),
                    name = $"{farmer.FirstName} {farmer.LastName}".Trim(),
                    email = farmer.Email ?? string.Empty,
                    contact = farmer.ContactNo,
                    address = farmer.AddressLine1,
                    district = farmer.District,
                    role = "Farmer",
                    status = farmer.AccountStatus
                }
            });
        }

        // GET: api/farmers (Used by AdminService)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllFarmers()
        {
            var farmers = await _context.Farmers
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new
                {
                    id = f.FarmerId,
                    name = (f.FirstName + " " + (f.LastName ?? "")).Trim(),
                    email = f.Email ?? "",
                    contact = f.ContactNo,
                    district = f.District,
                    status = f.AccountStatus
                })
                .ToListAsync();

            return Ok(farmers);
        }

        // PATCH: api/farmers/{id}/status (Used by AdminService)
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateFarmerStatus(int id, [FromBody] UpdateStatusRequest dto)
        {
            var farmer = await _context.Farmers.FirstOrDefaultAsync(f => f.FarmerId == id);
            if (farmer == null)
            {
                return NotFound(new { message = "Farmer not found." });
            }

            farmer.AccountStatus = dto.Status.Trim();
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Farmer status updated to {farmer.AccountStatus}."
            });
        }

        public class UpdateStatusRequest
        {
            public string Status { get; set; } = string.Empty;
        }
    }
}