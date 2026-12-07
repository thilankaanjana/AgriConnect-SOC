using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierService.DTOs;
using SupplierService.Services;

namespace SupplierService.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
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
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetMyInventory()
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var items = await _inventoryService.GetMyInventoryAsync(supplierId.Value);
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetInventoryById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid inventory item ID." });
            }

            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var item = await _inventoryService.GetInventoryByIdAsync(id, supplierId.Value);
            if (item == null)
            {
                return NotFound(new { message = "Inventory item not found." });
            }

            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> CreateInventory([FromBody] CreateInventoryItemDto dto)
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var result = await _inventoryService.CreateInventoryAsync(supplierId.Value, dto);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return CreatedAtAction(nameof(GetInventoryById), new { id = result.Data!.Id }, result.Data);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> UpdateInventory(int id, [FromBody] UpdateInventoryItemDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid inventory item ID." });
            }

            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var result = await _inventoryService.UpdateInventoryAsync(id, supplierId.Value, dto);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return Ok(result.Data);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid inventory item ID." });
            }

            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var result = await _inventoryService.DeleteInventoryAsync(id, supplierId.Value);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return NoContent();
        }

        [HttpGet("stock-history")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetStockHistory()
        {
            int? supplierId = GetSupplierId();
            if (!supplierId.HasValue)
            {
                return Unauthorized(new { message = "Supplier identity is missing." });
            }

            var history = await _inventoryService.GetStockHistoryAsync(supplierId.Value);
            return Ok(history);
        }

        [HttpGet("supplier-stock")]
        [Authorize(Roles = "Farmer")]
        [ProducesResponseType(typeof(List<SupplierStockItemDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupplierStock(
            [FromQuery] string? search = null,
            [FromQuery] string? district = null)
        {
            search = (search ?? "").Trim();
            district = (district ?? "").Trim();

            if (search.Length > 100)
            {
                return BadRequest(new { message = "Search must not exceed 100 characters." });
            }

            if (district.Length > 100)
            {
                return BadRequest(new { message = "District must not exceed 100 characters." });
            }

            var stock = await _inventoryService.GetSupplierStockForFarmersAsync(search, district);
            return Ok(stock);
        }
    }
}