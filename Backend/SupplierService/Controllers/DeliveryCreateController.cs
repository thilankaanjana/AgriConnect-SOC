using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.Models;

namespace SupplierService.Controllers
{
    // FarmerService calls this after the farmer confirms an order, so the supplier sees a delivery.
    [ApiController]
    [Route("api/deliveries")]
    public class DeliveryCreateController : ControllerBase
    {
        private readonly SupplierDbContext _context;
        public DeliveryCreateController(SupplierDbContext context) { _context = context; }

        public class CreateDeliveryDto
        {
            public int QuotationId { get; set; }
            public int OrderId { get; set; }
        }

        [HttpPost("from-order")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> FromOrder([FromBody] CreateDeliveryDto dto)
        {
            var q = await _context.Quotations.FirstOrDefaultAsync(x => x.QuotationId == dto.QuotationId);
            if (q == null) return NotFound(new { message = "Quotation not found." });

            bool exists = await _context.Deliveries.AnyAsync(d => d.OrderId == dto.OrderId);
            if (!exists)
            {
                _context.Deliveries.Add(new Delivery
                {
                    QuotationId = dto.QuotationId,
                    OrderId = dto.OrderId,
                    DeliveryStatus = "Processing",
                    UpdatedAt = DateTime.UtcNow
                });
            }
            q.Status = "Order Confirmed";
            _context.SupplierNotifications.Add(new SupplierNotification
            {
                SupplierId = q.SupplierId,
                Title = "Order confirmed",
                Message = "A farmer confirmed your quotation QUO" + q.QuotationId + ". Please prepare the delivery.",
                Link = "~/Supplier/Deliveries.aspx",
                ReferenceType = "Order",
                ReferenceId = dto.OrderId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return Ok(new { message = "Delivery created." });
        }
    }
}
