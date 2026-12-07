using AdminService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    [ApiController]
    [Route("api/admin/transactions")]
    [Authorize(Roles = "Admin")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionMonitoringService _transactionService;

        public TransactionsController(ITransactionMonitoringService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactions([FromQuery] string? type = null)
        {
            if (!string.IsNullOrEmpty(type) &&
                type != "Request" &&
                type != "Quotation" &&
                type != "Order" &&
                type != "Sale")
            {
                return BadRequest(new
                {
                    message = "Invalid transaction type. Use Request, Quotation, Order or Sale."
                });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _transactionService.GetTransactionsAsync(type, token);
            return Ok(result);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetTransactionSummary()
        {
            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var summary = await _transactionService.GetTransactionSummaryAsync(token);
            return Ok(summary);
        }
    }
}