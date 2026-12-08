using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.DTOs;
using OfficerService.Models;

namespace OfficerService.Services
{
    public class GuidelineService : IGuidelineService
    {
        private readonly OfficerDbContext _context;

        public GuidelineService(OfficerDbContext context)
        {
            _context = context;
        }

        private static GuidelineDto MapToDto(Advisory advisory)
        {
            string authorName = advisory.Officer != null
                ? $"{advisory.Officer.FirstName} {advisory.Officer.LastName}".Trim()
                : "Agricultural Officer";

            if (string.IsNullOrWhiteSpace(authorName))
            {
                authorName = "Agricultural Officer";
            }

            return new GuidelineDto
            {
                Id = advisory.AdvisoryId,
                Title = advisory.Topic,
                Author = authorName,
                Date = advisory.PublishedDate.ToString("yyyy-MM-dd"),
                Text = advisory.Message
            };
        }

        public async Task<List<GuidelineDto>> GetGuidelinesAsync(int? limit = null)
        {
            var query = _context.Advisories
                .Include(a => a.Officer)
                .Where(a => a.AdvisoryType == "PublicGuideline")
                .OrderByDescending(a => a.PublishedDate)
                .ThenByDescending(a => a.AdvisoryId);

            var records = limit.HasValue
                ? await query.Take(limit.Value).ToListAsync()
                : await query.ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        public async Task<GuidelineDto?> GetGuidelineByIdAsync(int id)
        {
            var advisory = await _context.Advisories
                .Include(a => a.Officer)
                .FirstOrDefaultAsync(a => a.AdvisoryId == id && a.AdvisoryType == "PublicGuideline");

            return advisory == null ? null : MapToDto(advisory);
        }

        public async Task<(bool Success, int StatusCode, string Message, GuidelineDto? Data)> PublishGuidelineAsync(
            int officerId,
            CreateGuidelineDto dto)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            if (officer == null)
            {
                return (false, 404, "Officer account not found.", null);
            }

            var advisory = new Advisory
            {
                OfficerId = officerId,
                AdvisoryType = "PublicGuideline",
                TargetCrop = "General",
                Topic = dto.Title.Trim(),
                Message = dto.Text.Trim(),
                SeverityLevel = "Medium",
                PublishedDate = DateTime.UtcNow,
                Officer = officer
            };

            _context.Advisories.Add(advisory);
            await _context.SaveChangesAsync();

            return (true, 201, "Guideline published successfully.", MapToDto(advisory));
        }

        public async Task<(bool Success, int StatusCode, string Message, GuidelineDto? Data)> UpdateGuidelineAsync(
            int id,
            int officerId,
            CreateGuidelineDto dto)
        {
            var advisory = await _context.Advisories
                .Include(a => a.Officer)
                .FirstOrDefaultAsync(a =>
                    a.AdvisoryId == id &&
                    a.OfficerId == officerId &&
                    a.AdvisoryType == "PublicGuideline");

            if (advisory == null)
            {
                return (false, 404, "Guideline not found or you are not its owner.", null);
            }

            advisory.Topic = dto.Title.Trim();
            advisory.Message = dto.Text.Trim();

            await _context.SaveChangesAsync();

            return (true, 200, "Guideline updated successfully.", MapToDto(advisory));
        }

        public async Task<(bool Success, int StatusCode, string Message)> DeleteGuidelineAsync(int id, int officerId)
        {
            var advisory = await _context.Advisories
                .FirstOrDefaultAsync(a =>
                    a.AdvisoryId == id &&
                    a.OfficerId == officerId &&
                    a.AdvisoryType == "PublicGuideline");

            if (advisory == null)
            {
                return (false, 404, "Guideline not found or you are not its owner.");
            }

            _context.Advisories.Remove(advisory);
            await _context.SaveChangesAsync();

            return (true, 204, "Guideline deleted successfully.");
        }
    }
}