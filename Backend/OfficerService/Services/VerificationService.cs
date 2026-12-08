using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.DTOs;
using OfficerService.Models;

namespace OfficerService.Services
{
    public class VerificationService : IVerificationService
    {
        private readonly OfficerDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public VerificationService(OfficerDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        private class RawSupplyRequest
        {
            public int Id { get; set; }
            public int FarmerId { get; set; }
            public string FarmerName { get; set; } = string.Empty;
            public string Item { get; set; } = string.Empty;
            public decimal Amount { get; set; }
            public string Unit { get; set; } = "kg";
            public string District { get; set; } = string.Empty;
            public string Location { get; set; } = string.Empty;
            public string PreferredDate { get; set; } = string.Empty;
            public DateTime Created { get; set; }
            public string Status { get; set; } = "Pending Verification";
        }

        private class RawQuotation
        {
            public int Id { get; set; }
            public int RequestId { get; set; }
            public int SupplierId { get; set; }
            public string SupplierName { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int Stock { get; set; }
            public string Delivery { get; set; } = string.Empty;
            public string Status { get; set; } = "Pending Verification";
            public DateTime Created { get; set; }
        }

        private async Task<List<RawSupplyRequest>> FetchRegionalRequestsAsync(string district, string? bearerToken)
        {
            var list = new List<RawSupplyRequest>();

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

                            string reqDistrict = el.TryGetProperty("district", out var dProp)
                                ? (dProp.GetString() ?? "")
                                : "";

                            if (!string.IsNullOrWhiteSpace(district) &&
                                !string.IsNullOrWhiteSpace(reqDistrict) &&
                                !reqDistrict.Equals(district, StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }

                            int farmerId = el.TryGetProperty("farmerId", out var fProp) ? fProp.GetInt32() : 0;
                            string farmerName = el.TryGetProperty("farmer", out var fnProp) && fnProp.ValueKind == JsonValueKind.String
                                ? (fnProp.GetString() ?? $"Farmer #{farmerId}")
                                : (farmerId > 0 ? $"Farmer #{farmerId}" : "Registered Farmer");

                            string item = el.TryGetProperty("itemName", out var iProp)
                                ? (iProp.GetString() ?? "")
                                : (el.TryGetProperty("item", out var iAlt) ? (iAlt.GetString() ?? "") : "");

                            decimal amount = el.TryGetProperty("quantity", out var qProp)
                                ? qProp.GetDecimal()
                                : (el.TryGetProperty("amount", out var aProp) ? aProp.GetDecimal() : 0m);

                            string unit = el.TryGetProperty("unit", out var uProp)
                                ? (uProp.GetString() ?? "kg")
                                : "kg";

                            string location = el.TryGetProperty("deliveryLocation", out var lProp)
                                ? (lProp.GetString() ?? reqDistrict)
                                : reqDistrict;

                            string prefDate = el.TryGetProperty("date", out var dtProp)
                                ? (dtProp.GetString() ?? "")
                                : "";

                            DateTime created = el.TryGetProperty("created", out var cProp) && cProp.ValueKind == JsonValueKind.String
                                && DateTime.TryParse(cProp.GetString(), out var parsed)
                                ? parsed
                                : DateTime.UtcNow;

                            string status = el.TryGetProperty("status", out var sProp)
                                ? (sProp.GetString() ?? "Pending Verification")
                                : "Pending Verification";

                            list.Add(new RawSupplyRequest
                            {
                                Id = reqId,
                                FarmerId = farmerId,
                                FarmerName = farmerName,
                                Item = item,
                                Amount = amount,
                                Unit = unit,
                                District = reqDistrict,
                                Location = location,
                                PreferredDate = prefDate,
                                Created = created,
                                Status = status
                            });
                        }
                    }
                }
            }
            catch
            {
                // Return empty list if FarmerService is unreachable
            }

            return list;
        }

        private async Task<List<RawQuotation>> FetchQuotationsByRequestAsync(int requestId, string? bearerToken)
        {
            var list = new List<RawQuotation>();

            try
            {
                var client = _httpClientFactory.CreateClient("SupplierService");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                var response = await client.GetAsync($"api/quotations/by-request/{requestId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);

                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in doc.RootElement.EnumerateArray())
                        {
                            int qId = el.TryGetProperty("id", out var idProp) ? idProp.GetInt32() : 0;
                            if (qId <= 0) continue;

                            int supplierId = el.TryGetProperty("supplierId", out var spProp) ? spProp.GetInt32() : 0;
                            string supplierName = el.TryGetProperty("supplier", out var snProp) && snProp.ValueKind == JsonValueKind.String
                                ? (snProp.GetString() ?? $"Supplier #{supplierId}")
                                : (supplierId > 0 ? $"Supplier #{supplierId}" : "Registered Supplier");

                            decimal price = el.TryGetProperty("price", out var pProp) ? pProp.GetDecimal() : 0m;
                            int stock = el.TryGetProperty("stock", out var stProp) ? stProp.GetInt32() : 0;
                            string delivery = el.TryGetProperty("delivery", out var delProp) ? (delProp.GetString() ?? "") : "";
                            string status = el.TryGetProperty("status", out var statusProp) ? (statusProp.GetString() ?? "Pending Verification") : "Pending Verification";

                            DateTime created = el.TryGetProperty("created", out var cProp) && cProp.ValueKind == JsonValueKind.String
                                && DateTime.TryParse(cProp.GetString(), out var parsed)
                                ? parsed
                                : DateTime.UtcNow;

                            list.Add(new RawQuotation
                            {
                                Id = qId,
                                RequestId = requestId,
                                SupplierId = supplierId,
                                SupplierName = supplierName,
                                Price = price,
                                Stock = stock,
                                Delivery = delivery,
                                Status = status,
                                Created = created
                            });
                        }
                    }
                }
            }
            catch
            {
                // Return empty list if SupplierService is unreachable
            }

            return list;
        }

        public async Task<List<VerificationRequestDto>> GetAssignedRequestsAsync(int officerId, string? bearerToken)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            if (officer == null)
            {
                return new List<VerificationRequestDto>();
            }

            var rawRequests = await FetchRegionalRequestsAsync(officer.District, bearerToken);

            var requestApprovals = await _context.Approvals
                .Where(a => a.VerificationType == "SupplyRequest")
                .ToListAsync();

            var latestApprovalByReq = requestApprovals
                .GroupBy(a => a.RequestId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.ActionDate).First());

            var results = new List<VerificationRequestDto>();

            foreach (var r in rawRequests.OrderByDescending(x => x.Created))
            {
                var quotes = await FetchQuotationsByRequestAsync(r.Id, bearerToken);
                latestApprovalByReq.TryGetValue(r.Id, out var approval);

                string effectiveStatus = approval != null ? approval.Status : r.Status;
                string qtyText = $"{r.Amount.ToString("0.##", CultureInfo.InvariantCulture)} {r.Unit}";

                results.Add(new VerificationRequestDto
                {
                    Id = r.Id,
                    RefNo = $"REQ{r.Id}",
                    Farmer = r.FarmerName,
                    ItemText = $"{r.Item} ({qtyText})",
                    District = r.District,
                    CreatedText = r.Created.ToString("yyyy-MM-dd"),
                    Created = r.Created,
                    Status = effectiveStatus,
                    Note = approval?.Remarks ?? string.Empty,
                    CanReview = effectiveStatus.Equals("Pending Verification", StringComparison.OrdinalIgnoreCase),
                    Item = r.Item,
                    Qty = qtyText,
                    Location = r.Location,
                    PreferredDate = r.PreferredDate,
                    QuotationsReceived = quotes.Count
                });
            }

            return results;
        }

        public async Task<VerificationRequestDto?> GetRequestDetailsAsync(int officerId, int requestId, string? bearerToken)
        {
            var all = await GetAssignedRequestsAsync(officerId, bearerToken);
            return all.FirstOrDefault(r => r.Id == requestId);
        }

        public async Task<List<VerificationQuotationDto>> GetAssignedQuotationsAsync(int officerId, string? bearerToken)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            if (officer == null)
            {
                return new List<VerificationQuotationDto>();
            }

            var rawRequests = await FetchRegionalRequestsAsync(officer.District, bearerToken);

            var quoteApprovals = await _context.Approvals
                .Where(a => a.VerificationType == "Quotation" && a.QuotationId.HasValue)
                .ToListAsync();

            var latestApprovalByQuote = quoteApprovals
                .GroupBy(a => a.QuotationId!.Value)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.ActionDate).First());

            var results = new List<VerificationQuotationDto>();

            foreach (var req in rawRequests)
            {
                var quotesForReq = await FetchQuotationsByRequestAsync(req.Id, bearerToken);
                string reqQtyText = $"{req.Amount.ToString("0.##", CultureInfo.InvariantCulture)} {req.Unit}";

                foreach (var q in quotesForReq)
                {
                    latestApprovalByQuote.TryGetValue(q.Id, out var approval);
                    string effectiveStatus = approval != null ? approval.Status : q.Status;

                    var otherQuotes = quotesForReq
                        .Where(other => other.Id != q.Id)
                        .Select(other => new OtherQuotationDto
                        {
                            Supplier = other.SupplierName,
                            Price = other.Price,
                            Delivery = other.Delivery
                        })
                        .ToList();

                    results.Add(new VerificationQuotationDto
                    {
                        Id = q.Id,
                        RequestId = req.Id,
                        RefNo = $"QUO{q.Id}",
                        RequestRef = $"REQ{req.Id}",
                        Supplier = q.SupplierName,
                        Price = q.Price,
                        Stock = q.Stock,
                        Delivery = q.Delivery,
                        Status = effectiveStatus,
                        CanReview = effectiveStatus.Equals("Pending Verification", StringComparison.OrdinalIgnoreCase),
                        Created = q.Created,
                        RequestedItem = req.Item,
                        RequestedQty = reqQtyText,
                        StockCoversRequest = q.Stock >= req.Amount,
                        OtherQuotations = otherQuotes
                    });
                }
            }

            return results.OrderByDescending(x => x.Created).ToList();
        }

        public async Task<VerificationQuotationDto?> GetQuotationDetailsAsync(int officerId, int quotationId, string? bearerToken)
        {
            var all = await GetAssignedQuotationsAsync(officerId, bearerToken);
            return all.FirstOrDefault(q => q.Id == quotationId);
        }

        public async Task<(bool Success, int StatusCode, string Message)> ReviewRequestAsync(
            int officerId,
            int requestId,
            VerificationDecisionDto dto,
            string? bearerToken)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            if (officer == null)
            {
                return (false, 404, "Officer account not found.");
            }

            var requestDetails = await GetRequestDetailsAsync(officerId, requestId, bearerToken);
            if (requestDetails == null)
            {
                return (false, 404, "Supply request not found or not assigned to your district.");
            }

            if (!requestDetails.CanReview)
            {
                return (false, 409, $"Supply request cannot be reviewed because its current status is '{requestDetails.Status}'.");
            }

            int passedCount = dto.PassedCheckIds?.Count ?? 0;

            var approval = new Approval
            {
                OfficerId = officerId,
                RequestId = requestId,
                VerificationType = "SupplyRequest",
                ComplianceStatus = dto.Decision == "Approved" ? "Compliant" : "Non-Compliant",
                Status = dto.Decision,
                PassedChecks = passedCount,
                TotalChecks = 3,
                Remarks = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(),
                ActionDate = DateTime.UtcNow
            };

            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();

            try
            {
                var client = _httpClientFactory.CreateClient("FarmerService");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                var payload = JsonSerializer.Serialize(new
                {
                    status = dto.Decision,
                    note = dto.Note
                });

                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                await client.PatchAsync($"api/supply-requests/{requestId}/status", content);
            }
            catch
            {
                // Keep audit decision saved even if FarmerService notification fails
            }

            return (true, 200, $"Supply request REQ{requestId} marked as {dto.Decision}.");
        }

        public async Task<(bool Success, int StatusCode, string Message)> ReviewQuotationAsync(
            int officerId,
            int quotationId,
            VerificationDecisionDto dto,
            string? bearerToken)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            if (officer == null)
            {
                return (false, 404, "Officer account not found.");
            }

            var quotationDetails = await GetQuotationDetailsAsync(officerId, quotationId, bearerToken);
            if (quotationDetails == null)
            {
                return (false, 404, "Quotation not found or linked request is outside your district.");
            }

            if (!quotationDetails.CanReview)
            {
                return (false, 409, $"Quotation cannot be reviewed because its current status is '{quotationDetails.Status}'.");
            }

            int passedCount = dto.PassedCheckIds?.Count ?? 0;

            var approval = new Approval
            {
                OfficerId = officerId,
                RequestId = quotationDetails.RequestId,
                QuotationId = quotationId,
                VerificationType = "Quotation",
                ComplianceStatus = dto.Decision == "Approved" ? "Compliant" : "Non-Compliant",
                Status = dto.Decision,
                PassedChecks = passedCount,
                TotalChecks = 3,
                Remarks = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(),
                ActionDate = DateTime.UtcNow
            };

            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();

            try
            {
                var client = _httpClientFactory.CreateClient("SupplierService");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                var payload = JsonSerializer.Serialize(new
                {
                    status = dto.Decision,
                    reviewNote = dto.Note
                });

                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                await client.PatchAsync($"api/quotations/{quotationId}/status", content);
            }
            catch
            {
                // Keep audit decision saved even if SupplierService notification fails
            }

            return (true, 200, $"Quotation QUO{quotationId} marked as {dto.Decision}.");
        }
    }
}