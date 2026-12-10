using FarmerService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    // SupplierService calls this when a delivery status changes (Processing -> Dispatched -> Delivered).
    [ApiController]
    [Route("api/orders")]
    public class OrderStatusController : ControllerBase
    {
        private readonly FarmerDbContext _context;
        public OrderStatusController(FarmerDbContext context) { _context = context; }

        public class OrderStatusDto
        {
            public int OrderId { get; set; }
            public string Status { get; set; } = string.Empty;
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatusDto dto)
        {
            var order = await _context.OrderInfos.FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return NotFound(new { message = "Order not found." });
            if (string.IsNullOrWhiteSpace(dto.Status)) return BadRequest(new { message = "Status is required." });

            order.OrderStatus = dto.Status.Trim();
            await _context.SaveChangesAsync();
            return Ok(new { id = order.OrderId, status = order.OrderStatus });
        }
    }
}
