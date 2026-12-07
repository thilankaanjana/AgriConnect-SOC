using SupplierService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Models;

namespace SupplierService.Controllers
{
    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/auth")]
    [Authorize(Roles = "Supplier")]
    public class PasswordController : ControllerBase
    {
        private readonly SupplierDbContext _context;
        private readonly PasswordHasher<Supplier> _hasher = new();

        public PasswordController(SupplierDbContext context)
        {
            _context = context;
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest dto)
        {
            if (!int.TryParse(User.FindFirst("sub")?.Value, out int id) || id <= 0)
                return Unauthorized(new { message = "User identity is missing." });

            if (dto == null || string.IsNullOrEmpty(dto.CurrentPassword) || string.IsNullOrEmpty(dto.NewPassword))
                return BadRequest(new { message = "Current and new password are required." });

            if (dto.NewPassword.Length < 6)
                return BadRequest(new { message = "The new password must be at least 6 characters." });

            var x = await _context.Suppliers.FirstOrDefaultAsync(f => f.SupplierId == id);
            if (x == null)
                return NotFound(new { message = "Account not found." });

            var check = _hasher.VerifyHashedPassword(x, x.Password, dto.CurrentPassword);
            if (check == PasswordVerificationResult.Failed)
                return BadRequest(new { message = "The current password is not correct." });

            x.Password = _hasher.HashPassword(x, dto.NewPassword);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Password changed successfully." });
        }
    }
}