using FarmerService.DTOs;
using FarmerService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmerService.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize(Roles = "Farmer")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private int? GetFarmerId()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (int.TryParse(idText, out int id) && id > 0)
            {
                return id;
            }
            return null;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            int? farmerId = GetFarmerId();
            if (!farmerId.HasValue)
            {
                return Unauthorized(new { message = "Farmer identity is missing." });
            }

            var orders = await _orderService.GetMyOrdersAsync(farmerId.Value);
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid order ID." });
            }

            int? farmerId = GetFarmerId();
            if (!farmerId.HasValue)
            {
                return Unauthorized(new { message = "Farmer identity is missing." });
            }

            var order = await _orderService.GetOrderByIdAsync(id, farmerId.Value);
            if (order == null)
            {
                return NotFound(new { message = "Order not found." });
            }

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            int? farmerId = GetFarmerId();
            if (!farmerId.HasValue)
            {
                return Unauthorized(new { message = "Farmer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _orderService.ConfirmOrderAsync(farmerId.Value, dto, token);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return CreatedAtAction(nameof(GetOrderById), new { id = result.Data!.Id }, result.Data);
        }
    }
}