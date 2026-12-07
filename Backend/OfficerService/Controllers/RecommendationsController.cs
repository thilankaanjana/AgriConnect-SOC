using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerService.DTOs;
using OfficerService.Services;

namespace OfficerService.Controllers
{
    [ApiController]
    [Route("api/recommendations")]
    [Authorize(Roles = "Officer")]
    public class RecommendationsController : ControllerBase
    {
        private readonly IRecommendationService _recommendationService;

        public RecommendationsController(IRecommendationService recommendationService)
        {
            _recommendationService = recommendationService;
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

        [HttpGet("assigned-requests")]
        public async Task<IActionResult> GetAssignedRequests()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var requests = await _recommendationService.GetAssignedRequestsAsync(officerId.Value, token);
            return Ok(requests);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyRecommendations()
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            var recommendations = await _recommendationService.GetMyRecommendationsAsync(officerId.Value);
            return Ok(recommendations);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRecommendation([FromBody] CreateRecommendationDto dto)
        {
            int? officerId = GetOfficerId();
            if (!officerId.HasValue)
            {
                return Unauthorized(new { message = "Officer identity is missing." });
            }

            string? token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var result = await _recommendationService.CreateRecommendationAsync(officerId.Value, dto, token);

            if (!result.Success)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return CreatedAtAction(nameof(GetMyRecommendations), new { id = result.Data!.Id }, result.Data);
        }
    }
}