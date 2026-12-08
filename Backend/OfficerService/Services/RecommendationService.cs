using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.DTOs;
using OfficerService.Models;

namespace OfficerService.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly OfficerDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public RecommendationService(OfficerDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        private static RecommendationDto MapToDto(Advisory advisory)
        {
            string officerName = advisory.Officer != null
                ? $"{advisory.Officer.FirstName} {advisory.Officer.LastName}".Trim()
                : "Agricultural Officer";

            return new RecommendationDto
            {
                Id = advisory.AdvisoryId,
                RequestId = advisory.RequestId ?? 0,
                RequestRef = advisory.RequestId.HasValue ? $"REQ{advisory.RequestId.Value}" : "",
                OfficerId = advisory.OfficerId,
                Officer = string.IsNullOrWhiteSpace(officerName) ? "Agricultural Officer" : officerName,
                Text = advisory.Message,
                Created = advisory.PublishedDate
            };
        }

        public async Task<List<OfficerRequestOptionDto>> GetAssignedRequestsAsync(int officerId, string? bearerToken)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            if (officer == null)
            {
                return new List<OfficerRequestOptionDto>();
            }

            var options = new List<OfficerRequestOptionDto>();

            try
            {
                var client = _httpClientFactory.CreateClient("FarmerService");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                var response = await client.GetAsync("api/supply-requests/regional");
                if (!response.IsSuccessStatusCode)
                {
                    response = await client.GetAsync("api/supply-requests");
                }

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);

                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in doc.RootElement.EnumerateArray())
                        {
                            int reqId = el.TryGetProperty("id", out var idProp) ? idProp.GetInt32() : 0;
                            if (reqId <= 0) continue;

                            string district = el.TryGetProperty("district", out var dProp)
                                ? (dProp.GetString() ?? "")
                                : "";

                            if (!string.IsNullOrWhiteSpace(officer.District) &&
                                !string.IsNullOrWhiteSpace(district) &&
                                !district.Equals(officer.District, StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }

                            string item = el.TryGetProperty("itemName", out var iProp)
                                ? (iProp.GetString() ?? "")
                                : (el.TryGetProperty("item", out var iAlt) ? (iAlt.GetString() ?? "") : "");

                            int farmerId = el.TryGetProperty("farmerId", out var fProp) ? fProp.GetInt32() : 0;
                            string farmerName = el.TryGetProperty("farmer", out var fnProp) && fnProp.ValueKind == JsonValueKind.String
                                ? (fnProp.GetString() ?? $"Farmer #{farmerId}")
                                : (farmerId > 0 ? $"Farmer #{farmerId}" : "Registered Farmer");

                            options.Add(new OfficerRequestOptionDto
                            {
                                Id = reqId,
                                RefNo = $"REQ{reqId}",
                                Item = item,
                                Farmer = farmerName
                            });
                        }
                    }
                }
            }
            catch
            {
                // Return empty list gracefully if FarmerService is unreachable
            }

            return options;
        }

        public async Task<List<RecommendationDto>> GetMyRecommendationsAsync(int officerId)
        {
            var records = await _context.Advisories
                .Include(a => a.Officer)
                .Where(a => a.OfficerId == officerId && a.AdvisoryType == "Recommendation")
                .OrderByDescending(a => a.PublishedDate)
                .ThenByDescending(a => a.AdvisoryId)
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        public async Task<(bool Success, int StatusCode, string Message, RecommendationDto? Data)> CreateRecommendationAsync(
            int officerId,
            CreateRecommendationDto dto,
            string? bearerToken)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            if (officer == null)
            {
                return (false, 404, "Officer account not found.", null);
            }

            string targetCrop = "General";

            try
            {
                var client = _httpClientFactory.CreateClient("FarmerService");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                var response = await client.GetAsync($"api/supply-requests/regional/{dto.RequestId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("district", out var dProp))
                    {
                        string reqDistrict = dProp.GetString() ?? "";
                        if (!string.IsNullOrWhiteSpace(reqDistrict) &&
                            !reqDistrict.Equals(officer.District, StringComparison.OrdinalIgnoreCase))
                        {
                            return (false, 403, "Supply request is outside your assigned district.", null);
                        }
                    }

                    if (root.TryGetProperty("itemName", out var iProp))
                    {
                        targetCrop = iProp.GetString() ?? "General";
                    }
                }
            }
            catch
            {
                // Allow recommendation creation if FarmerService lookup is offline
            }

            var advisory = new Advisory
            {
                OfficerId = officerId,
                RequestId = dto.RequestId,
                AdvisoryType = "Recommendation",
                TargetCrop = string.IsNullOrWhiteSpace(targetCrop) ? "General" : targetCrop,
                Topic = $"Recommendation for REQ{dto.RequestId}",
                Message = dto.Text.Trim(),
                SeverityLevel = "Medium",
                PublishedDate = DateTime.UtcNow,
                Officer = officer
            };

            _context.Advisories.Add(advisory);
            await _context.SaveChangesAsync();

            return (true, 201, "Recommendation saved successfully.", MapToDto(advisory));
        }
    }
}