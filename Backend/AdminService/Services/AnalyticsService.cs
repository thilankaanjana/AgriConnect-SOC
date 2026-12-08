using System.Net.Http.Headers;
using System.Text.Json;
using AdminService.DTOs;

namespace AdminService.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUserManagementService _userService;
        private readonly ITransactionMonitoringService _transactionService;
        private readonly IHttpClientFactory _httpClientFactory;

        public AnalyticsService(
            IUserManagementService userService,
            ITransactionMonitoringService transactionService,
            IHttpClientFactory httpClientFactory)
        {
            _userService = userService;
            _transactionService = transactionService;
            _httpClientFactory = httpClientFactory;
        }

        private async Task<JsonDocument?> FetchJsonAsync(string clientName, string endpoint, string? bearerToken)
        {
            try
            {
                var client = _httpClientFactory.CreateClient(clientName);
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                var response = await client.GetAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonDocument.Parse(json);
                }
            }
            catch
            {
                // Ignore if downstream service is unreachable
            }

            return null;
        }

        public async Task<AnalyticsSummaryDto> GetSummaryAsync(string? bearerToken)
        {
            var users = await _userService.GetUsersAsync(null, bearerToken);
            var txPage = await _transactionService.GetTransactionsAsync(null, bearerToken);

            var quotations = txPage.Transactions
                .Where(t => t.Type == "Quotation")
                .ToList();

            int approvedQuotes = quotations.Count(q =>
                q.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
                q.Status.Equals("Selected", StringComparison.OrdinalIgnoreCase) ||
                q.Status.Equals("Not Selected", StringComparison.OrdinalIgnoreCase));

            int rejectedQuotes = quotations.Count(q =>
                q.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase));

            int decided = approvedQuotes + rejectedQuotes;
            string approvalRate = decided == 0
                ? "-"
                : $"{Math.Round((double)approvedQuotes / decided * 100)}%";

            return new AnalyticsSummaryDto
            {
                TotalUsers = users.Count,
                SupplyRequests = txPage.Stats.SupplyRequests,
                Quotations = txPage.Stats.Quotations,
                ConfirmedOrders = txPage.Stats.ConfirmedOrders,
                OrderValue = txPage.Stats.OrderValue,
                QuotationApprovalRate = approvalRate
            };
        }

        public async Task<List<AnalyticsCountDto>> GetUsersByRoleAsync(string? bearerToken)
        {
            var users = await _userService.GetUsersAsync(null, bearerToken);
            var roles = new[] { "Farmer", "Supplier", "Officer", "Admin" };

            return roles.Select(role => new AnalyticsCountDto
            {
                Label = role,
                Count = users.Count(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase))
            }).ToList();
        }

        public async Task<List<AnalyticsCountDto>> GetRequestsByStatusAsync(string? bearerToken)
        {
            var txPage = await _transactionService.GetTransactionsAsync("Request", bearerToken);
            var statuses = new[] { "Pending Verification", "Approved", "Rejected", "Order Confirmed" };

            return statuses.Select(st => new AnalyticsCountDto
            {
                Label = st,
                Count = txPage.Transactions.Count(t => t.Status.Equals(st, StringComparison.OrdinalIgnoreCase))
            }).ToList();
        }

        public async Task<List<AnalyticsCountDto>> GetQuotationsByStatusAsync(string? bearerToken)
        {
            var txPage = await _transactionService.GetTransactionsAsync("Quotation", bearerToken);
            var statuses = new[] { "Pending Verification", "Approved", "Rejected", "Selected", "Not Selected", "Closed" };

            return statuses.Select(st => new AnalyticsCountDto
            {
                Label = st,
                Count = txPage.Transactions.Count(t => t.Status.Equals(st, StringComparison.OrdinalIgnoreCase))
            }).ToList();
        }

        public async Task<List<AnalyticsCountDto>> GetDeliveriesAsync(string? bearerToken)
        {
            var txPage = await _transactionService.GetTransactionsAsync("Order", bearerToken);
            var statuses = new[] { "Processing", "Dispatched", "Delivered" };

            return statuses.Select(st => new AnalyticsCountDto
            {
                Label = st,
                Count = txPage.Transactions.Count(t => t.Status.Equals(st, StringComparison.OrdinalIgnoreCase))
            }).ToList();
        }

        public async Task<List<AnalyticsCountDto>> GetRequestsByDistrictAsync(string? bearerToken)
        {
            var districtCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            using var doc = await FetchJsonAsync("FarmerService", "api/supply-requests", bearerToken);
            if (doc != null && doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    string district = el.TryGetProperty("district", out var dProp)
                        ? (dProp.GetString() ?? "").Trim()
                        : "";

                    if (!string.IsNullOrWhiteSpace(district))
                    {
                        districtCounts[district] = districtCounts.GetValueOrDefault(district, 0) + 1;
                    }
                }
            }

            return districtCounts
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => kv.Key)
                .Select(kv => new AnalyticsCountDto
                {
                    Label = kv.Key,
                    Count = kv.Value
                })
                .ToList();
        }

        public async Task<MarketplaceAnalyticsDto> GetMarketplaceAnalyticsAsync(string? bearerToken)
        {
            int vegCount = 0;
            int fruitCount = 0;
            int grainCount = 0;
            int soldOutCount = 0;

            using var doc = await FetchJsonAsync("FarmerService", "api/crop-listings/all", bearerToken)
                          ?? await FetchJsonAsync("FarmerService", "api/marketplace/crops", bearerToken);

            if (doc != null)
            {
                JsonElement arrayElement = default;
                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    arrayElement = doc.RootElement;
                }
                else if (doc.RootElement.TryGetProperty("items", out var itemsProp) && itemsProp.ValueKind == JsonValueKind.Array)
                {
                    arrayElement = itemsProp;
                }

                if (arrayElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in arrayElement.EnumerateArray())
                    {
                        string status = el.TryGetProperty("status", out var sProp)
                            ? (sProp.GetString() ?? "Available")
                            : "Available";

                        if (!status.Equals("Available", StringComparison.OrdinalIgnoreCase))
                        {
                            soldOutCount++;
                            continue;
                        }

                        string category = el.TryGetProperty("category", out var cProp)
                            ? (cProp.GetString() ?? "")
                            : "";

                        if (category.Equals("Vegetables", StringComparison.OrdinalIgnoreCase))
                            vegCount++;
                        else if (category.Equals("Fruits", StringComparison.OrdinalIgnoreCase))
                            fruitCount++;
                        else if (category.Equals("Grains", StringComparison.OrdinalIgnoreCase))
                            grainCount++;
                    }
                }
            }

            return new MarketplaceAnalyticsDto
            {
                ActiveListingsByCategory = new List<AnalyticsCountDto>
                {
                    new() { Label = "Vegetables", Count = vegCount },
                    new() { Label = "Fruits", Count = fruitCount },
                    new() { Label = "Grains", Count = grainCount }
                },
                SoldOut = soldOutCount
            };
        }

        public async Task<AdminAnalyticsDto> GetAnalyticsAsync(string? bearerToken)
        {
            return new AdminAnalyticsDto
            {
                Summary = await GetSummaryAsync(bearerToken),
                UsersByRole = await GetUsersByRoleAsync(bearerToken),
                SupplyRequestsByStatus = await GetRequestsByStatusAsync(bearerToken),
                QuotationsByStatus = await GetQuotationsByStatusAsync(bearerToken),
                DeliveriesByStatus = await GetDeliveriesAsync(bearerToken),
                RequestsByDistrict = await GetRequestsByDistrictAsync(bearerToken),
                Marketplace = await GetMarketplaceAnalyticsAsync(bearerToken)
            };
        }
    }
}