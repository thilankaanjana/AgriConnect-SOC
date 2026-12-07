using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierService.DTOs;
using SupplierService.Services;

namespace SupplierService.Controllers
{
    [ApiController]
    [Route("api/deliveries")]
    [Authorize(Roles = "Supplier")]
    public class DeliveriesController : ControllerBase
    {
        private readonly IDeliveryService _deliveryService;

        public DeliveriesController(IDeliveryService deliveryService)
        {
            _deliveryService = deliveryService;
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

        [HttpGet]
        public async Task<IActionResult> GetMyDeliveries()
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var deliveries = await _deliveryService.GetMyDeliveriesAsync(supplierId.Value);
            return Ok(deliveries);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDeliveryById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid delivery ID." });
            }

            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var delivery = await _deliveryService.GetDeliveryByIdAsync(id, supplierId.Value);
            if (delivery == null)
            {
                return NotFound(new { message = "Delivery record not found." });
            }

            return Ok(delivery);
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateDeliveryStatus(
            int id,
            [FromBody] DispatchOrderDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid delivery ID." });
            }

            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _deliveryService.UpdateDeliveryStatusAsync(id, supplierId.Value, dto, token);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return Ok(new
            {
                message = result.Message,
                delivery = result.Data
            });
        }
    }
}