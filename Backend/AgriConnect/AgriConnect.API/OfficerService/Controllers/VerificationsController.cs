using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerService.DTOs;
using OfficerService.Services;

namespace OfficerService.Controllers
{
    [ApiController]
    [Route("api/verifications")]
    [Authorize(Roles = "Officer")]
    public class VerificationsController : ControllerBase
    {
        private readonly IVerificationService _verificationService;

        public VerificationsController(IVerificationService verificationService)
        {
            _verificationService = verificationService;
        }

        private int? GetOfficerId()
        {
            string? idText = User.FindFirst("sub")?.Value;
            if (int.TryParse(idText, out int id) && id > 0)
            {
                return id;
            }
            return null;
        }

        [HttpGet("requests")]
        public async Task<IActionResult> GetAssignedRequests()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var requests = await _verificationService.GetAssignedRequestsAsync(officerId.Value, token);
            return Ok(requests);
        }

        [HttpGet("requests/{id:int}")]
        public async Task<IActionResult> GetRequestDetails(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid request ID" });
            }

            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var request = await _verificationService.GetRequestDetailsAsync(officerId.Value, id, token);
            if (request == null)
            {
                return NotFound(new { message = "Supply request not found." });
            }

            return Ok(request);
        }

        [HttpGet("quotations")]
        public async Task<IActionResult> GetAssignedQuotations()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var quotations = await _verificationService.GetAssignedQuotationsAsync(officerId.Value, token);
            return Ok(quotations);
        }

        [HttpGet("quotations/{id:int}")]
        public async Task<IActionResult> GetQuotationDetails(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid quotation ID" });
            }

            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var quotation = await _verificationService.GetQuotationDetailsAsync(officerId.Value, id, token);
            if (quotation == null)
            {
                return NotFound(new { message = "Quotation not found." });
            }

            return Ok(quotation);
        }

        [HttpGet("checklists")]
        public IActionResult GetChecklists()
        {
            var requestChecks = new[]
            {
                new
                {
                    Id = 1,
                    Text = "The requested item is a permitted agricultural input"
                },
                new
                {
                    Id = 2,
                    Text = "The quantity is suitable for the farm's needs"
                },
                new
                {
                    Id = 3,
                    Text = "The delivery location is within the service region"
                }
            };

            var quotationChecks = new[]
            {
                new
                {
                    Id = 1,
                    Text = "The quoted price is within the normal market range"
                },
                new
                {
                    Id = 2,
                    Text = "The supplier's stock covers the requested quantity"
                },
                new
                {
                    Id = 3,
                    Text = "The delivery estimate is acceptable"
                }
            };

            return Ok(new
            {
                requestChecks,
                quotationChecks
            });
        }

        [HttpPost("requests/{id:int}/decision")]
        public async Task<IActionResult> ReviewRequest(int id, [FromBody] VerificationDecisionDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid request ID" });
            }

            var error = ValidateDecision(dto);
            if (error != null)
            {
                return error;
            }

            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _verificationService.ReviewRequestAsync(officerId.Value, id, dto, token);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return Ok(new
            {
                message = result.Message,
                decisionSaved = true
            });
        }

        [HttpPost("quotations/{id:int}/decision")]
        public async Task<IActionResult> ReviewQuotation(int id, [FromBody] VerificationDecisionDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid quotation ID" });
            }

            var error = ValidateDecision(dto);
            if (error != null)
            {
                return error;
            }

            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _verificationService.ReviewQuotationAsync(officerId.Value, id, dto, token);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return Ok(new
            {
                message = result.Message,
                decisionSaved = true
            });
        }

        private IActionResult? ValidateDecision(VerificationDecisionDto dto)
        {
            var selected = dto.PassedCheckIds ?? new List<int>();

            if (selected.Any(id => id < 1 || id > 3) || selected.Distinct().Count() != selected.Count)
            {
                return BadRequest(new
                {
                    message = "Invalid or duplicate compliance check IDs."
                });
            }

            if (dto.Decision == "Approved")
            {
                bool allPassed = selected.OrderBy(id => id).SequenceEqual(new[] { 1, 2, 3 });
                if (!allPassed)
                {
                    return BadRequest(new
                    {
                        message = "All 3 compliance checks must pass before approval."
                    });
                }
            }

            if (dto.Decision == "Rejected" && string.IsNullOrWhiteSpace(dto.Note))
            {
                return BadRequest(new
                {
                    message = "Officer note is required when rejecting."
                });
            }

            return null;
        }
    }
}