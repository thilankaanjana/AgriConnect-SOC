using System.Globalization;
using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    // Buyer orders on crop listings (farmer_db.crop_order). Replaces the 501 placeholder.
    [ApiController]
    [Route("api/crop-orders")]
    [Authorize(Roles = "Farmer")]
    public class CropOrdersController : ControllerBase
    {
        private readonly FarmerDbContext _context;
        public CropOrdersController(FarmerDbContext context) { _context = context; }

        private static object ToDto(CropOrder o)
        {
            string farmer = o.Crop?.Farmer != null ? (o.Crop.Farmer.FirstName + " " + o.Crop.Farmer.LastName).Trim() : "";
            string unit = o.Crop?.Unit ?? "kg";
            return new
            {
                id = o.CropOrderId,
                cropId = o.CropId,
                crop = o.Crop?.CropName ?? "",
                farmerId = o.Crop?.FarmerId ?? 0,
                farmer = farmer,
                buyerName = o.BuyerName,
                buyerPhone = o.BuyerContact,
                buyerAddress = o.DeliveryAddressLine1 ?? "",
                quantity = o.OrderedQty.ToString("0.##", CultureInfo.InvariantCulture) + " " + unit,
                total = o.TotalAmount,
                note = o.BuyerNote ?? "",
                created = o.OrderDate,
                status = o.OrderStatus,
                refNo = "BUY" + o.CropOrderId
            };
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] CreateCropOrderDto dto)
        {
            var crop = await _context.Croplistings.Include(c => c.Farmer).FirstOrDefaultAsync(c => c.CropId == dto.CropId);
            if (crop == null || crop.Status != "Available")
                return BadRequest(new { message = "This crop is no longer available." });
            if (dto.Quantity <= 0) return BadRequest(new { message = "Enter the quantity you want to buy." });
            if (crop.AvailableQty > 0 && dto.Quantity > crop.AvailableQty)
                return BadRequest(new { message = "Only " + crop.AvailableQty.ToString("0.##", CultureInfo.InvariantCulture) + " " + crop.Unit + " is available." });

            var order = new CropOrder
            {
                CropId = crop.CropId,
                BuyerName = dto.BuyerName.Trim(),
                BuyerRole = "Buyer",
                BuyerContact = dto.BuyerPhone.Trim(),
                OrderedQty = dto.Quantity,
                UnitPriceAtOrder = crop.UnitPrice,
                TotalAmount = dto.Quantity * crop.UnitPrice,
                DeliveryAddressLine1 = dto.BuyerAddress,
                BuyerNote = dto.Note,
                OrderStatus = "Pending",
                OrderDate = DateTime.UtcNow
            };
            // the buyer's quantity leaves the stock; the listing becomes Sold Out at zero
            if (crop.AvailableQty <= 0)
            {
                var mm = System.Text.RegularExpressions.Regex.Match(crop.QtyText ?? "", @"([0-9]*\.?[0-9]+)");
                decimal start = 0;
                if (mm.Success) decimal.TryParse(mm.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out start);
                crop.AvailableQty = start;
            }
            crop.AvailableQty = Math.Max(0, crop.AvailableQty - dto.Quantity);
            crop.QtyText = crop.AvailableQty.ToString("0.##", CultureInfo.InvariantCulture) + " " + crop.Unit;
            if (crop.AvailableQty <= 0) crop.Status = "Sold Out";

            _context.CropOrders.Add(order);
            _context.FarmerNotifications.Add(new FarmerNotification
            {
                FarmerId = crop.FarmerId,
                Title = "New buyer order",
                Message = "New order from " + order.BuyerName + ": " + dto.Quantity.ToString("0.##", CultureInfo.InvariantCulture) + " " + crop.Unit + " of " + crop.CropName + ".",
                Link = "~/Farmer/CropOrders.aspx",
                ReferenceType = "CropOrder",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            order.Crop = crop;
            return StatusCode(201, ToDto(order));
        }

        [HttpGet("my")]
        public async Task<IActionResult> Mine()
        {
            if (!int.TryParse(User.FindFirst("sub")?.Value, out int fid)) return Unauthorized(new { message = "Farmer identity is missing." });
            var list = await _context.CropOrders.Include(o => o.Crop).ThenInclude(c => c.Farmer)
                .Where(o => o.Crop.FarmerId == fid).OrderByDescending(o => o.CropOrderId).ToListAsync();
            return Ok(list.Select(ToDto));
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateCropOrderStatusDto dto)
        {
            if (!int.TryParse(User.FindFirst("sub")?.Value, out int fid)) return Unauthorized(new { message = "Farmer identity is missing." });
            var o = await _context.CropOrders.Include(x => x.Crop).ThenInclude(c => c.Farmer)
                .FirstOrDefaultAsync(x => x.CropOrderId == id && x.Crop.FarmerId == fid);
            if (o == null) return NotFound(new { message = "Order not found." });

            bool ok = (o.OrderStatus == "Pending" && (dto.Status == "Accepted" || dto.Status == "Declined"))
                   || (o.OrderStatus == "Accepted" && (dto.Status == "Completed" || dto.Status == "Declined"));
            if (!ok) return Conflict(new { message = "This order is already " + o.OrderStatus.ToLower() + "." });

            o.OrderStatus = dto.Status;
            if (dto.Status == "Declined" && o.Crop != null)
            {
                // declined order: the quantity goes back to the listing
                o.Crop.AvailableQty += o.OrderedQty;
                o.Crop.QtyText = o.Crop.AvailableQty.ToString("0.##", CultureInfo.InvariantCulture) + " " + o.Crop.Unit;
                if (o.Crop.Status == "Sold Out") o.Crop.Status = "Available";
            }
            await _context.SaveChangesAsync();
            return Ok(ToDto(o));
        }
    }
}
