using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerService.DTOs;
using OfficerService.Services;

namespace OfficerService.Controllers
{
    [ApiController]
    [Route("api/guidelines")]
    public class GuidelinesController : ControllerBase
    {
        private readonly IGuidelineService _guidelineService;

        public GuidelinesController(IGuidelineService guidelineService)
        {
            _guidelineService = guidelineService;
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

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetGuidelines([FromQuery] int? limit = null)
        {
            if (limit.HasValue && (limit.Value < 1 || limit.Value > 100))
            {
                return BadRequest(new
                {
                    message = "Limit must be between 1 and 100."
                });
            }

            var result = await _guidelineService.GetGuidelinesAsync(limit);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetGuidelineById(int id)
        {
            var guideline = await _guidelineService.GetGuidelineByIdAsync(id);
            if (guideline == null)
            {
                return NotFound(new
                {
                    message = "Guideline not found."
                });
            }

            return Ok(guideline);
        }

        [HttpPost]
        [Authorize(Roles = "Officer")]
        public async Task<IActionResult> PublishGuideline([FromBody] CreateGuidelineDto dto)
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Officer identity is missing."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Text))
            {
                return BadRequest(new
                {
                    message = "Title and text are required."
                });
            }

            var result = await _guidelineService.PublishGuidelineAsync(officerId.Value, dto);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return CreatedAtAction(
                nameof(GetGuidelineById),
                new { id = result.Data!.Id },
                result.Data);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Officer")]
        public async Task<IActionResult> UpdateGuideline(int id, [FromBody] CreateGuidelineDto dto)
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Officer identity is missing."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Text))
            {
                return BadRequest(new
                {
                    message = "Title and text are required."
                });
            }

            var result = await _guidelineService.UpdateGuidelineAsync(id, officerId.Value, dto);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return Ok(new
            {
                message = result.Message,
                guideline = result.Data
            });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Officer")]
        public async Task<IActionResult> DeleteGuideline(int id)
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new
                {
                    message = "Officer identity is missing."
                });
            }

            var result = await _guidelineService.DeleteGuidelineAsync(id, officerId.Value);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return NoContent();
        }
    }
}