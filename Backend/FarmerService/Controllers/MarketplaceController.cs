using FarmerService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    // Public marketplace (no login). Reads farmer_db.croplisting.
    [ApiController]
    [Route("api/marketplace")]
    [AllowAnonymous]
    public class MarketplaceController : ControllerBase
    {
        private readonly FarmerDbContext _context;
        public MarketplaceController(FarmerDbContext context) { _context = context; }

        // all listings (Available + Sold Out); the UI filters / searches itself
        [HttpGet("all-crops")]
        public async Task<IActionResult> AllCrops()
        {
            var list = await _context.Croplistings.Include(c => c.Farmer)
                .OrderByDescending(c => c.CropId).ToListAsync();
            return Ok(list.Select(CropListingsController.ToDto));
        }

        [HttpGet("crops")]
        public async Task<IActionResult> Crops([FromQuery] string? q = null)
        {
            q = (q ?? "").Trim();
            if (q.Length > 100) return BadRequest(new { message = "Search text must not exceed 100 characters." });
            var query = _context.Croplistings.Include(c => c.Farmer).Where(c => c.Status == "Available");
            if (q.Length > 0) query = query.Where(c => c.CropName.Contains(q) || (c.Location ?? "").Contains(q));
            var list = await query.OrderByDescending(c => c.CropId).ToListAsync();
            return Ok(list.Select(CropListingsController.ToDto));
        }

        [HttpGet("crops/{id:int}")]
        public async Task<IActionResult> Crop(int id)
        {
            var c = await _context.Croplistings.Include(x => x.Farmer).FirstOrDefaultAsync(x => x.CropId == id);
            return c == null ? NotFound(new { message = "Crop not found." }) : Ok(CropListingsController.ToDto(c));
        }

        [HttpGet("stats")]
        public async Task<IActionResult> Stats()
        {
            return Ok(new
            {
                activeFarmers = await _context.Farmers.CountAsync(f => f.AccountStatus == "Active"),
                liveListings = await _context.Croplistings.CountAsync(c => c.Status == "Available")
            });
        }
    }
}
