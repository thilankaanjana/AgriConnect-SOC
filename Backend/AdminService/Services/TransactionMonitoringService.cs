using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using AdminService.DTOs;

namespace AdminService.Services
{
    public class TransactionMonitoringService : ITransactionMonitoringService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TransactionMonitoringService(IHttpClientFactory httpClientFactory)
        {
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
                // Ignore if downstream service is offline
            }

            return null;
        }

        private static DateTime ParseDate(JsonElement el, string propName)
        {
            if (el.TryGetProperty(propName, out var prop) &&
                prop.ValueKind == JsonValueKind.String &&
                DateTime.TryParse(prop.GetString(), out var dt))
            {
                return dt;
            }
            return DateTime.UtcNow;
        }

        public async Task<TransactionsPageDto> GetTransactionsAsync(string? type, string? bearerToken)
        {
            var rows = new List<TransactionRowDto>();
            int requestCount = 0;
            int quotationCount = 0;
            int orderCount = 0;
            decimal orderValue = 0m;

            using (var reqDoc = await FetchJsonAsync("FarmerService", "api/supply-requests", bearerToken))
            {
                if (reqDoc != null && reqDoc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in reqDoc.RootElement.EnumerateArray())
                    {
                        requestCount++;
                        int id = el.TryGetProperty("id", out var idP) ? idP.GetInt32() : 0;
                        string item = el.TryGetProperty("itemName", out var iP) ? (iP.GetString() ?? "")
                            : (el.TryGetProperty("item", out var iAlt) ? (iAlt.GetString() ?? "") : "");
                        decimal qty = el.TryGetProperty("quantity", out var qP) ? qP.GetDecimal()
                            : (el.TryGetProperty("amount", out var aP) ? aP.GetDecimal() : 0m);
                        string unit = el.TryGetProperty("unit", out var uP) ? (uP.GetString() ?? "kg") : "kg";
                        int farmerId = el.TryGetProperty("farmerId", out var fP) ? fP.GetInt32() : 0;
                        string status = el.TryGetProperty("status", out var sP) ? (sP.GetString() ?? "Pending Verification") : "Pending Verification";
                        DateTime created = ParseDate(el, "created");

                        rows.Add(new TransactionRowDto
                        {
                            Created = created,
                            DateText = created.ToString("yyyy-MM-dd"),
                            Type = "Request",
                            Reference = $"REQ{id}",
                            Parties = farmerId > 0 ? $"Farmer #{farmerId}" : "Registered Farmer",
                            Details = $"{item} ({qty.ToString("0.##", CultureInfo.InvariantCulture)} {unit})",
                            Amount = 0m,
                            Status = status
                        });
                    }
                }
            }

            using (var quoDoc = await FetchJsonAsync("SupplierService", "api/quotations/all", bearerToken)
                              ?? await FetchJsonAsync("SupplierService", "api/quotations", bearerToken))
            {
                if (quoDoc != null && quoDoc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in quoDoc.RootElement.EnumerateArray())
                    {
                        quotationCount++;
                        int id = el.TryGetProperty("id", out var idP) ? idP.GetInt32() : 0;
                        int reqId = el.TryGetProperty("requestId", out var rP) ? rP.GetInt32() : 0;
                        decimal price = el.TryGetProperty("price", out var pP) ? pP.GetDecimal() : 0m;
                        string itemText = el.TryGetProperty("itemText", out var itP) ? (itP.GetString() ?? "") : "";
                        string status = el.TryGetProperty("status", out var sP) ? (sP.GetString() ?? "Pending Verification") : "Pending Verification";
                        DateTime created = ParseDate(el, "created");

                        rows.Add(new TransactionRowDto
                        {
                            Created = created,
                            DateText = created.ToString("yyyy-MM-dd"),
                            Type = "Quotation",
                            Reference = $"QUO{id}",
                            Parties = $"For REQ{reqId}",
                            Details = itemText,
                            Amount = price,
                            Status = status
                        });
                    }
                }
            }

            using (var ordDoc = await FetchJsonAsync("FarmerService", "api/orders/all", bearerToken)
                              ?? await FetchJsonAsync("FarmerService", "api/orders", bearerToken))
            {
                if (ordDoc != null && ordDoc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in ordDoc.RootElement.EnumerateArray())
                    {
                        orderCount++;
                        int id = el.TryGetProperty("id", out var idP) ? idP.GetInt32() : 0;
                        decimal price = el.TryGetProperty("price", out var pP) ? pP.GetDecimal() : 0m;
                        orderValue += price;

                        string farmer = el.TryGetProperty("farmerName", out var fP) ? (fP.GetString() ?? "Farmer") : "Farmer";
                        string supplier = el.TryGetProperty("supplier", out var spP) ? (spP.GetString() ?? "Supplier") : "Supplier";
                        string item = el.TryGetProperty("item", out var iP) ? (iP.GetString() ?? "") : "";
                        string qty = el.TryGetProperty("qty", out var qP) ? (qP.GetString() ?? "") : "";
                        string status = el.TryGetProperty("deliveryStatus", out var dP) ? (dP.GetString() ?? "Processing") : "Processing";
                        DateTime created = ParseDate(el, "created");

                        rows.Add(new TransactionRowDto
                        {
                            Created = created,
                            DateText = created.ToString("yyyy-MM-dd"),
                            Type = "Order",
                            Reference = $"ORD{id}",
                            Parties = $"{farmer} ↔ {supplier}",
                            Details = $"{item} ({qty})".Trim(),
                            Amount = price,
                            Status = status
                        });
                    }
                }
            }

            using (var cropOrdDoc = await FetchJsonAsync("FarmerService", "api/crop-orders/all", bearerToken)
                                  ?? await FetchJsonAsync("FarmerService", "api/crop-orders", bearerToken))
            {
                if (cropOrdDoc != null && cropOrdDoc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in cropOrdDoc.RootElement.EnumerateArray())
                    {
                        int id = el.TryGetProperty("id", out var idP) ? idP.GetInt32() : 0;
                        decimal total = el.TryGetProperty("totalAmount", out var tP) ? tP.GetDecimal()
                            : (el.TryGetProperty("price", out var pP) ? pP.GetDecimal() : 0m);
                        string buyer = el.TryGetProperty("buyerName", out var bP) ? (bP.GetString() ?? "Buyer") : "Buyer";
                        string crop = el.TryGetProperty("cropName", out var cP) ? (cP.GetString() ?? "Crop Listing") : "Crop Listing";
                        string status = el.TryGetProperty("status", out var sP) ? (sP.GetString() ?? "Pending") : "Pending";
                        DateTime created = ParseDate(el, "created");

                        rows.Add(new TransactionRowDto
                        {
                            Created = created,
                            DateText = created.ToString("yyyy-MM-dd"),
                            Type = "Sale",
                            Reference = $"SALE{id}",
                            Parties = $"Buyer: {buyer}",
                            Details = crop,
                            Amount = total,
                            Status = status
                        });
                    }
                }
            }

            var filtered = string.IsNullOrWhiteSpace(type)
                ? rows
                : rows.Where(r => r.Type.Equals(type.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

            return new TransactionsPageDto
            {
                Stats = new TransactionSummaryDto
                {
                    SupplyRequests = requestCount,
                    Quotations = quotationCount,
                    ConfirmedOrders = orderCount,
                    OrderValue = orderValue
                },
                SelectedType = type ?? string.Empty,
                Transactions = filtered.OrderByDescending(r => r.Created).ToList()
            };
        }

        public async Task<TransactionSummaryDto> GetTransactionSummaryAsync(string? bearerToken)
        {
            var page = await GetTransactionsAsync(null, bearerToken);
            return page.Stats;
        }
    }
}