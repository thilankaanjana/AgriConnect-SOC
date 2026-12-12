using System.Globalization;
using FarmerService.Data;
using FarmerService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    // Database-backed crop listings (farmer_db.croplisting). Replaces the old in-memory version.
    [ApiController]
    [Route("api/crops")]
    [Authorize(Roles = "Farmer")]
    public class CropListingsController : ControllerBase
    {
        private readonly FarmerDbContext _context;
        public CropListingsController(FarmerDbContext context) { _context = context; }

        public class CropInputDto
        {
            public string Name { get; set; } = "";
            public string Qty { get; set; } = "";
            public decimal Price { get; set; }
            public string? Tag { get; set; }
            public string Location { get; set; } = "";
            public string Contact { get; set; } = "";
            public string? Photo { get; set; }
            public string? Category { get; set; }
        }

        private int? FarmerId()
        {
            return int.TryParse(User.FindFirst("sub")?.Value, out int id) && id > 0 ? id : (int?)null;
        }

        internal static object ToDto(Croplisting c)
        {
            string farmer = c.Farmer != null ? (c.Farmer.FirstName + " " + c.Farmer.LastName).Trim() : "";
            return new
            {
                id = c.CropId,
                farmerId = c.FarmerId,
                farmer = farmer,
                name = c.CropName,
                qty = string.IsNullOrWhiteSpace(c.QtyText)
                    ? c.AvailableQty.ToString("0.##", CultureInfo.InvariantCulture) + " " + c.Unit
                    : c.QtyText,
                price = c.UnitPrice,
                location = c.Location ?? "",
                contact = c.ContactNo ?? "",
                photo = c.CropImage ?? "",
                category = c.Variety ?? "",
                tag = c.QualityLabel == "None" ? "" : c.QualityLabel,
                status = c.Status,
                created = c.CreatedAt
            };
        }

        private static string? Validate(CropInputDto d)
        {
            if (string.IsNullOrWhiteSpace(d.Name)) return "Crop name is required.";
            if (string.IsNullOrWhiteSpace(d.Qty)) return "Quantity is required.";
            if (d.Price < 1) return "Price must be at least Rs. 1.";
            if (string.IsNullOrWhiteSpace(d.Location)) return "Location is required.";
            if (string.IsNullOrWhiteSpace(d.Contact)) return "Contact number is required.";
            if (!string.IsNullOrEmpty(d.Tag) && d.Tag != "Organic" && d.Tag != "Pesticide-free") return "Invalid quality label.";
            return null;
        }

        private static void Apply(Croplisting c, CropInputDto d)
        {
            var m = System.Text.RegularExpressions.Regex.Match(d.Qty.Trim(), @"^\s*([0-9]*\.?[0-9]+)\s*([A-Za-z]*)");
            decimal amount = 0;
            if (m.Success) decimal.TryParse(m.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out amount);
            string unit = m.Success && m.Groups[2].Value.Length > 0 ? m.Groups[2].Value : "kg";
            string qty = amount.ToString("0.##", CultureInfo.InvariantCulture) + " " + unit;
            c.CropName = d.Name.Trim();
            c.AvailableQty = amount;
            c.Unit = unit;
            c.QtyText = qty;
            c.UnitPrice = d.Price;
            c.QualityLabel = string.IsNullOrEmpty(d.Tag) ? "None" : d.Tag;
            c.Location = d.Location.Trim();
            c.ContactNo = d.Contact.Trim();
            if (!string.IsNullOrWhiteSpace(d.Photo)) c.CropImage = d.Photo;
            if (!string.IsNullOrWhiteSpace(d.Category)) c.Variety = d.Category.Trim();
        }

        [HttpGet]
        [HttpGet("my")]
        public async Task<IActionResult> GetMine()
        {
            int? id = FarmerId();
            if (!id.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            var list = await _context.Croplistings.Include(c => c.Farmer)
                .Where(c => c.FarmerId == id.Value).OrderByDescending(c => c.CropId).ToListAsync();
            return Ok(list.Select(ToDto));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CropInputDto dto)
        {
            int? id = FarmerId();
            if (!id.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            string? error = Validate(dto);
            if (error != null) return BadRequest(new { message = error });

            var c = new Croplisting { FarmerId = id.Value, Status = "Available", CreatedAt = DateTime.UtcNow };
            Apply(c, dto);
            _context.Croplistings.Add(c);
            await _context.SaveChangesAsync();
            return StatusCode(201, ToDto(c));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CropInputDto dto)
        {
            int? fid = FarmerId();
            if (!fid.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            string? error = Validate(dto);
            if (error != null) return BadRequest(new { message = error });
            var c = await _context.Croplistings.FirstOrDefaultAsync(x => x.CropId == id && x.FarmerId == fid.Value);
            if (c == null) return NotFound(new { message = "Crop listing not found." });
            Apply(c, dto);
            await _context.SaveChangesAsync();
            return Ok(ToDto(c));
        }

        private async Task<IActionResult> SetStatus(int id, string status)
        {
            int? fid = FarmerId();
            if (!fid.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            var c = await _context.Croplistings.FirstOrDefaultAsync(x => x.CropId == id && x.FarmerId == fid.Value);
            if (c == null) return NotFound(new { message = "Crop listing not found." });
            c.Status = status;
            await _context.SaveChangesAsync();
            return Ok(ToDto(c));
        }

        [HttpPut("{id:int}/sold-out")]
        public Task<IActionResult> SoldOut(int id) { return SetStatus(id, "Sold Out"); }

        [HttpPut("{id:int}/relist")]
        public Task<IActionResult> Relist(int id) { return SetStatus(id, "Available"); }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            int? fid = FarmerId();
            if (!fid.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            var c = await _context.Croplistings.FirstOrDefaultAsync(x => x.CropId == id && x.FarmerId == fid.Value);
            if (c == null) return NotFound(new { message = "Crop listing not found." });
            _context.Croplistings.Remove(c);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}