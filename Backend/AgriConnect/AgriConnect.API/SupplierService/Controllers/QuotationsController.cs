using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierService.DTOs;
using SupplierService.Services;

namespace SupplierService.Controllers
{
    [ApiController]
    [Route("api/quotations")]
    public class QuotationsController : ControllerBase
    {
        private readonly IQuotationService _quotationService;

        public QuotationsController(IQuotationService quotationService)
        {
            _quotationService = quotationService;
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

        [HttpGet("supply-requests")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetSupplyRequests([FromQuery] bool onlyOpen = false)
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var requests = await _quotationService.GetRegionalSupplyRequestsAsync(supplierId.Value, onlyOpen, token);
            return Ok(requests);
        }

        [HttpGet]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetMyQuotations()
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var quotations = await _quotationService.GetMyQuotationsAsync(supplierId.Value);
            return Ok(quotations);
        }

        [HttpGet("by-request/{requestId:int}")]
        [Authorize(Roles = "Supplier,Farmer,Officer")]
        public async Task<IActionResult> GetQuotationsByRequestId(int requestId)
        {
            if (requestId <= 0)
            {
                return BadRequest(new { message = "Invalid supply request ID." });
            }

            var quotations = await _quotationService.GetQuotationsByRequestIdAsync(requestId);
            return Ok(quotations);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Supplier,Farmer,Officer")]
        public async Task<IActionResult> GetQuotationById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid quotation ID." });
            }

            string? role = User.FindFirst("role")?.Value;
            int? supplierFilter = string.Equals(role, "Supplier", StringComparison.OrdinalIgnoreCase)
                ? GetSupplierId()
                : null;

            var quotation = await _quotationService.GetQuotationByIdAsync(id, supplierFilter);
            if (quotation == null)
            {
                return NotFound(new { message = "Quotation not found." });
            }

            return Ok(quotation);
        }

        [HttpPost]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> CreateQuotation([FromBody] CreateQuotationDto dto)
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _quotationService.CreateQuotationAsync(supplierId.Value, dto, token);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return CreatedAtAction(nameof(GetQuotationById), new { id = result.Data!.Id }, result.Data);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> UpdateQuotation(int id, [FromBody] UpdateQuotationDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid quotation ID." });
            }

            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var result = await _quotationService.UpdateQuotationAsync(id, supplierId.Value, dto);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return Ok(result.Data);
        }
    }
}