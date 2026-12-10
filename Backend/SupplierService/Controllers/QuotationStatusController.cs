using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;

namespace SupplierService.Controllers
{
    // OfficerService calls this after the officer approves / rejects a quotation.
    [ApiController]
    [Route("api/quotations")]
    public class QuotationStatusController : ControllerBase
    {
        private readonly SupplierDbContext _context;
        public QuotationStatusController(SupplierDbContext context) { _context = context; }

        public class QuotationStatusDto
        {
            public string Status { get; set; } = string.Empty;
            public string? Note { get; set; }
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Officer")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] QuotationStatusDto dto)
        {
            var q = await _context.Quotations.FirstOrDefaultAsync(x => x.QuotationId == id);
            if (q == null) return NotFound(new { message = "Quotation not found." });
            if (string.IsNullOrWhiteSpace(dto.Status)) return BadRequest(new { message = "Status is required." });

            q.Status = dto.Status.Trim();
            q.ReviewNote = dto.Note;
            _context.SupplierNotifications.Add(new SupplierService.Models.SupplierNotification
            {
                SupplierId = q.SupplierId,
                Title = "Quotation " + q.Status,
                Message = "Your quotation QUO" + q.QuotationId + " was " + q.Status.ToLower() + " by the officer." + (string.IsNullOrWhiteSpace(dto.Note) ? "" : " Note: " + dto.Note),
                Link = "~/Supplier/MyQuotations.aspx",
                ReferenceType = "Quotation",
                ReferenceId = q.QuotationId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return Ok(new { id = q.QuotationId, status = q.Status });
        }
    }
}
