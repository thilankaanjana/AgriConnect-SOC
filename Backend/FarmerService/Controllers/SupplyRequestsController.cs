using System.Globalization;
using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    // Database-backed version (replaces the old in-memory list).
    [ApiController]
    [Route("api/supply-requests")]
    public class SupplyRequestsController : ControllerBase
    {
        private readonly ISupplyRequestService _service;
        private readonly FarmerDbContext _context;

        public SupplyRequestsController(ISupplyRequestService service, FarmerDbContext context)
        {
            _service = service;
            _context = context;
        }

        private int? GetUserId()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (int.TryParse(idText, out int id) && id > 0) return id;
            return null;
        }

        // ---------- Farmer ----------
        [HttpGet]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> GetMine()
        {
            int? farmerId = GetUserId();
            if (!farmerId.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            return Ok(await _service.GetMyRequestsAsync(farmerId.Value));
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> GetOne(int id)
        {
            int? farmerId = GetUserId();
            if (!farmerId.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            var r = await _service.GetRequestByIdAsync(id, farmerId.Value);
            return r == null ? NotFound(new { message = "Supply request not found." }) : Ok(r);
        }

        [HttpPost]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Create([FromBody] CreateSupplyRequestDto dto)
        {
            int? farmerId = GetUserId();
            if (!farmerId.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            var r = await _service.CreateRequestAsync(farmerId.Value, dto);
            if (!r.Success) return BadRequest(new { message = r.ErrorMessage });
            return StatusCode(201, r.Data);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateSupplyRequestDto dto)
        {
            int? farmerId = GetUserId();
            if (!farmerId.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            var r = await _service.UpdateRequestAsync(id, farmerId.Value, dto);
            if (!r.Success) return StatusCode(r.StatusCode, new { message = r.Message });
            return Ok(r.Data);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Delete(int id)
        {
            int? farmerId = GetUserId();
            if (!farmerId.HasValue) return Unauthorized(new { message = "Farmer identity is missing." });
            var r = await _service.DeleteRequestAsync(id, farmerId.Value);
            if (!r.Success) return StatusCode(r.StatusCode, new { message = r.Message });
            return NoContent();
        }

        // ---------- Supplier / Officer (called by SupplierService, OfficerService and the UI) ----------
        private static object ToRegional(FarmerService.Models.Supplyrequest r)
        {
            string address = string.Join(", ",
                new[] { r.DeliveryAddressLine1, r.DeliveryAddressLine2, r.DeliveryAddressLine3 }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
            string farmerName = r.Farmer != null ? (r.Farmer.FirstName + " " + r.Farmer.LastName).Trim() : "";
            string qty = r.RequiredQty.ToString("0.##", CultureInfo.InvariantCulture);

            return new
            {
                id = r.RequestId,
                farmerId = r.FarmerId,
                farmer = farmerName,
                refNo = "REQ" + r.RequestId,
                item = r.ItemName,
                itemName = r.ItemName,
                amount = r.RequiredQty,
                quantity = r.RequiredQty,
                qty = qty + " " + r.Unit,
                unit = r.Unit,
                district = r.DeliveryDistrict,
                location = address,
                deliveryLocation = address,
                date = r.ExpectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                created = r.CreatedAt,
                status = r.Status,
                reviewNote = r.ReviewNote ?? "",
                note = r.ReviewNote ?? ""
            };
        }

        [HttpGet("regional")]
        [Authorize(Roles = "Supplier,Officer,Admin")]
        public async Task<IActionResult> GetRegional()
        {
            var list = await _context.Supplyrequests
                .Include(r => r.Farmer)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return Ok(list.Select(ToRegional));
        }

        [HttpGet("regional/{id:int}")]
        [Authorize(Roles = "Supplier,Officer,Admin")]
        public async Task<IActionResult> GetRegionalOne(int id)
        {
            var r = await _context.Supplyrequests.Include(x => x.Farmer)
                .FirstOrDefaultAsync(x => x.RequestId == id);
            return r == null ? NotFound(new { message = "Supply request not found." }) : Ok(ToRegional(r));
        }

        public class StatusUpdateDto
        {
            public string Status { get; set; } = string.Empty;
            public string? Note { get; set; }
        }

        // Called by OfficerService after a verification decision.
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Officer")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Status))
                return BadRequest(new { message = "Status is required." });

            var r = await _context.Supplyrequests.FirstOrDefaultAsync(x => x.RequestId == id);
            if (r == null) return NotFound(new { message = "Supply request not found." });

            r.Status = dto.Status.Trim();
            r.ReviewNote = dto.Note;
            int? officerId = GetUserId();
            if (officerId.HasValue) r.AssignedOfficerId = officerId.Value;
            _context.FarmerNotifications.Add(new FarmerService.Models.FarmerNotification
            {
                FarmerId = r.FarmerId,
                Title = "Request " + r.Status,
                Message = "Your supply request REQ" + r.RequestId + " was " + r.Status.ToLower() + " by the officer." + (string.IsNullOrWhiteSpace(dto.Note) ? "" : " Note: " + dto.Note),
                Link = "~/Farmer/SupplyRequest.aspx",
                ReferenceType = "SupplyRequest",
                ReferenceId = r.RequestId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return Ok(ToRegional(r));
        }
    }
}
