using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;

namespace OfficerService.Controllers
{
    // lets the farmer read the officer's advice for his own request
    [ApiController]
    [Route("api/recommendations")]
    public class RecommendationsByRequestController : ControllerBase
    {
        private readonly OfficerDbContext _context;
        public RecommendationsByRequestController(OfficerDbContext context) { _context = context; }

        [HttpGet("by-request/{requestId:int}")]
        [Authorize(Roles = "Farmer,Officer")]
        public async Task<IActionResult> ByRequest(int requestId)
        {
            var list = await _context.Advisories.Include(a => a.Officer)
                .Where(a => a.RequestId == requestId).OrderByDescending(a => a.PublishedDate).ToListAsync();
            return Ok(list.Select(a => new
            {
                id = a.AdvisoryId,
                requestId = a.RequestId ?? 0,
                officerId = a.OfficerId,
                officer = a.Officer != null ? (a.Officer.FirstName + " " + a.Officer.LastName).Trim() : "Agricultural Officer",
                text = a.Message,
                created = a.PublishedDate
            }));
        }
    }
}
