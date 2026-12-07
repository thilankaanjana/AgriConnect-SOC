using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.Services;

namespace SupplierService.Controllers
{
    [ApiController]
    [Route("api/suppliers")]
    public class SuppliersController : ControllerBase
    {
        private readonly SupplierDbContext _context;
        private readonly ISupplierAuthService _authService;

        public SuppliersController(SupplierDbContext context, ISupplierAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        private int? GetSupplierId()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (int.TryParse(idText, out int id) && id > 0)
            {
                return id;
            }
            return null;
        }

        // POST: api/suppliers/validate-registration
        [HttpPost("validate-registration")]
        [AllowAnonymous]
        public IActionResult ValidateRegistration([FromBody] RegisterSupplierDto dto)
        {
            return Ok(new
            {
                message = "Supplier registration data is valid.",
                validationPassed = true
            });
        }

        // POST: api/suppliers/register
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterSupplier([FromBody] RegisterSupplierDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            return StatusCode(result.StatusCode, result.Payload);
        }

        // GET: api/suppliers/me
        [HttpGet("me")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetMyProfile()
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == supplierId.Value);
            if (supplier == null)
            {
                return NotFound(new { message = "Supplier profile not found." });
            }

            string fullAddress = string.Join(", ",
                new[] { supplier.AddressLine1, supplier.AddressLine2, supplier.AddressLine3 }
                .Where(x => !string.IsNullOrWhiteSpace(x)));

            return Ok(new
            {
                id = supplier.SupplierId.ToString(),
                name = supplier.CompanyName,
                email = supplier.Email ?? string.Empty,
                contact = supplier.ContactNo,
                address = fullAddress,
                district = supplier.District,
                role = "Supplier",
                status = supplier.AccountStatus
            });
        }

        // PUT: api/suppliers/me
        [HttpPut("me")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateSupplierProfileDto dto)
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == supplierId.Value);
            if (supplier == null)
            {
                return NotFound(new { message = "Supplier profile not found." });
            }

            string trimmedContact = dto.Contact.Trim();
            string trimmedEmail = dto.Email.Trim();

            bool duplicateExists = await _context.Suppliers.AnyAsync(s =>
                s.SupplierId != supplierId.Value &&
                (s.ContactNo == trimmedContact || (s.Email != null && s.Email.ToLower() == trimmedEmail.ToLower())));

            if (duplicateExists)
            {
                return Conflict(new { message = "Another supplier account already uses this mobile number or email." });
            }

            supplier.CompanyName = dto.Name.Trim();
            supplier.Email = trimmedEmail;
            supplier.ContactNo = trimmedContact;
            supplier.District = dto.District.Trim();
            supplier.AddressLine1 = dto.Address.Trim();
            supplier.AddressLine2 = null;
            supplier.AddressLine3 = null;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Supplier profile updated successfully.",
                profile = new
                {
                    id = supplier.SupplierId.ToString(),
                    name = supplier.CompanyName,
                    email = supplier.Email ?? string.Empty,
                    contact = supplier.ContactNo,
                    address = supplier.AddressLine1,
                    district = supplier.District,
                    role = "Supplier",
                    status = supplier.AccountStatus
                }
            });
        }

        // GET: api/suppliers (Used by AdminService)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllSuppliers()
        {
            var suppliers = await _context.Suppliers
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => new
                {
                    id = s.SupplierId,
                    name = s.CompanyName,
                    email = s.Email ?? "",
                    contact = s.ContactNo,
                    district = s.District,
                    status = s.AccountStatus
                })
                .ToListAsync();

            return Ok(suppliers);
        }

        // PATCH: api/suppliers/{id}/status (Used by AdminService)
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSupplierStatus(int id, [FromBody] UpdateStatusRequest dto)
        {
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == id);
            if (supplier == null)
            {
                return NotFound(new { message = "Supplier not found." });
            }

            supplier.AccountStatus = dto.Status.Trim();
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Supplier status updated to {supplier.AccountStatus}."
            });
        }

        public class UpdateStatusRequest
        {
            public string Status { get; set; } = string.Empty;
        }
    }
}