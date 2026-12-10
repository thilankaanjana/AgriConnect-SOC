using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.Models;

namespace SupplierService.Services
{
    public class QuotationService : IQuotationService
    {
        private readonly SupplierDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public QuotationService(SupplierDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        private static SupplierQuotationDto MapToDto(Quotation q)
        {
            string itemText = q.Item != null
                ? $"{q.Item.ItemName} ({q.AvailableStock.ToString("0.##", CultureInfo.InvariantCulture)} {q.Item.Unit})"
                : $"Request #{q.RequestId} ({q.AvailableStock.ToString("0.##", CultureInfo.InvariantCulture)} units)";

            return new SupplierQuotationDto
            {
                Id = q.QuotationId,
                RequestId = q.RequestId,
                SupplierId = q.SupplierId,
                RefNo = $"QUO{q.QuotationId}",
                RequestRef = $"REQ{q.RequestId}",
                ItemText = itemText,
                Price = q.QuotedPrice,
                Stock = (int)Math.Round(q.AvailableStock),
                Delivery = q.DeliveryEstimate,
                Status = q.Status,
                ReviewNote = q.ReviewNote ?? string.Empty,
                Created = q.CreatedAt
            };
        }

        public async Task<List<SupplierSupplyRequestDto>> GetRegionalSupplyRequestsAsync(
            int supplierId,
            bool onlyOpen,
            string? bearerToken)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

            if (supplier == null)
            {
                return new List<SupplierSupplyRequestDto>();
            }

            var myQuotes = await _context.Quotations
                .Where(q => q.SupplierId == supplierId)
                .ToDictionaryAsync(q => q.RequestId, q => q.Status);

            var results = new List<SupplierSupplyRequestDto>();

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

                            string district = el.TryGetProperty("district", out var distProp)
                                ? (distProp.GetString() ?? "")
                                : "";

                            if (!string.IsNullOrWhiteSpace(supplier.District) &&
                                !string.IsNullOrWhiteSpace(district) &&
                                !district.Equals(supplier.District, StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }

                            string status = el.TryGetProperty("status", out var stProp)
                                ? (stProp.GetString() ?? "Pending Verification")
                                : "Pending Verification";

                            string item = el.TryGetProperty("itemName", out var itemProp)
                                ? (itemProp.GetString() ?? "")
                                : (el.TryGetProperty("item", out var itemAlt) ? (itemAlt.GetString() ?? "") : "");

                            decimal amount = el.TryGetProperty("quantity", out var qtyProp)
                                ? qtyProp.GetDecimal()
                                : (el.TryGetProperty("amount", out var amtProp) ? amtProp.GetDecimal() : 0m);

                            string unit = el.TryGetProperty("unit", out var unitProp)
                                ? (unitProp.GetString() ?? "kg")
                                : "kg";

                            string location = el.TryGetProperty("deliveryLocation", out var locProp)
                                ? (locProp.GetString() ?? district)
                                : district;

                            string date = el.TryGetProperty("date", out var dateProp)
                                ? (dateProp.GetString() ?? "")
                                : "";

                            DateTime created = el.TryGetProperty("created", out var crProp) && crProp.ValueKind == JsonValueKind.String
                                && DateTime.TryParse(crProp.GetString(), out var parsedDate)
                                ? parsedDate
                                : DateTime.UtcNow;

                            int farmerId = el.TryGetProperty("farmerId", out var fProp) ? fProp.GetInt32() : 0;

                            bool hasQuoted = myQuotes.TryGetValue(reqId, out string? quoteStatus);
                            bool isAcceptingQuotes =
                                status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
                                status.Equals("Verified", StringComparison.OrdinalIgnoreCase) ||
                                status.Equals("Open", StringComparison.OrdinalIgnoreCase) ||
                                status.Equals("Pending Verification", StringComparison.OrdinalIgnoreCase);

                            bool canQuote = !hasQuoted && isAcceptingQuotes &&
                                            supplier.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase);

                            if (onlyOpen && !canQuote)
                            {
                                continue;
                            }

                            results.Add(new SupplierSupplyRequestDto
                            {
                                Id = reqId,
                                RefNo = $"REQ{reqId}",
                                Farmer = farmerId > 0 ? $"Farmer #{farmerId}" : "Registered Farmer",
                                Item = item,
                                Qty = $"{amount.ToString("0.##", CultureInfo.InvariantCulture)} {unit}",
                                Amount = amount,
                                Unit = unit,
                                Location = location,
                                District = district,
                                Date = date,
                                Created = created,
                                Status = status,
                                MyQuote = hasQuoted ? (quoteStatus ?? "Submitted") : string.Empty,
                                CanQuote = canQuote
                            });
                        }
                    }
                }
            }
            catch
            {
                // Return empty list gracefully if FarmerService is offline
            }

            return results;
        }

        public async Task<IEnumerable<SupplierQuotationDto>> GetMyQuotationsAsync(int supplierId)
        {
            var quotations = await _context.Quotations
                .Include(q => q.Item)
                .Where(q => q.SupplierId == supplierId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return quotations.Select(MapToDto);
        }

        public async Task<IEnumerable<SupplierQuotationDto>> GetQuotationsByRequestIdAsync(int requestId)
        {
            var quotations = await _context.Quotations
                .Include(q => q.Item)
                .Where(q => q.RequestId == requestId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return quotations.Select(MapToDto);
        }

        public async Task<SupplierQuotationDto?> GetQuotationByIdAsync(int quotationId, int? supplierId = null)
        {
            var query = _context.Quotations
                .Include(q => q.Item)
                .Where(q => q.QuotationId == quotationId);

            if (supplierId.HasValue)
            {
                query = query.Where(q => q.SupplierId == supplierId.Value);
            }

            var quotation = await query.FirstOrDefaultAsync();
            return quotation == null ? null : MapToDto(quotation);
        }

        public async Task<(bool Success, int StatusCode, string Message, SupplierQuotationDto? Data)> CreateQuotationAsync(
            int supplierId,
            CreateQuotationDto dto,
            string? bearerToken)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

            if (supplier == null)
            {
                return (false, 404, "Supplier profile not found.", null);
            }

            if (!supplier.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 403, "Only active supplier accounts can submit quotations.", null);
            }

            bool duplicateExists = await _context.Quotations
                .AnyAsync(q => q.SupplierId == supplierId && q.RequestId == dto.RequestId);

            if (duplicateExists)
            {
                return (false, 409, "You have already submitted a quotation for this supply request.", null);
            }

            if (dto.Stock <= 0)
            {
                return (false, 400, "Available stock must be greater than zero to submit a quotation.", null);
            }

            int? matchedItemId = null;
            int? farmerId = null;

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

                    if (root.TryGetProperty("farmerId", out var fProp))
                    {
                        farmerId = fProp.GetInt32();
                    }

                    if (root.TryGetProperty("district", out var dProp))
                    {
                        string reqDistrict = dProp.GetString() ?? "";
                        if (!string.IsNullOrWhiteSpace(reqDistrict) &&
                            !reqDistrict.Equals(supplier.District, StringComparison.OrdinalIgnoreCase))
                        {
                            return (false, 400, "Supply request district does not match your registered district.", null);
                        }
                    }

                    if (root.TryGetProperty("itemName", out var iProp))
                    {
                        string itemName = (iProp.GetString() ?? "").Trim().ToLower();
                        var invItem = await _context.Inventories
                            .FirstOrDefaultAsync(i => i.SupplierId == supplierId && i.ItemName.ToLower() == itemName);

                        if (invItem != null)
                        {
                            if (invItem.QtyInStock < dto.Stock)
                            {
                                return (false, 400, $"Insufficient inventory stock. Available in inventory: {invItem.QtyInStock}.", null);
                            }
                            matchedItemId = invItem.ItemId;
                        }
                    }
                }
            }
            catch
            {
                // Proceed if FarmerService lookup endpoint is unreachable
            }

            if (matchedItemId == null)
            {
                var fallbackItem = await _context.Inventories
                    .FirstOrDefaultAsync(i => i.SupplierId == supplierId && i.QtyInStock >= dto.Stock);
                matchedItemId = fallbackItem?.ItemId;
            }

            var quotation = new Quotation
            {
                SupplierId = supplierId,
                ItemId = matchedItemId,
                RequestId = dto.RequestId,
                FarmerId = farmerId,
                QuotedPrice = dto.Price,
                AvailableStock = dto.Stock,
                DeliveryEstimate = dto.Delivery.Trim(),
                Status = "Pending Verification",
                CreatedAt = DateTime.UtcNow
            };

            _context.Quotations.Add(quotation);
            await _context.SaveChangesAsync();

            if (matchedItemId.HasValue)
            {
                quotation.Item = await _context.Inventories.FindAsync(matchedItemId.Value);
            }

            return (true, 201, "Quotation submitted for Officer verification.", MapToDto(quotation));
        }

        public async Task<(bool Success, int StatusCode, string Message, SupplierQuotationDto? Data)> UpdateQuotationAsync(
            int quotationId,
            int supplierId,
            UpdateQuotationDto dto)
        {
            var quotation = await _context.Quotations
                .Include(q => q.Item)
                .FirstOrDefaultAsync(q => q.QuotationId == quotationId && q.SupplierId == supplierId);

            if (quotation == null)
            {
                return (false, 404, "Quotation not found.", null);
            }

            if (quotation.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
                quotation.Status.Equals("Order Confirmed", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 409, "Approved or confirmed quotations cannot be modified.", null);
            }

            if (dto.Stock <= 0)
            {
                return (false, 400, "Available stock must be greater than zero.", null);
            }

            quotation.QuotedPrice = dto.Price;
            quotation.AvailableStock = dto.Stock;
            quotation.DeliveryEstimate = dto.Delivery.Trim();
            quotation.Status = "Pending Verification";

            await _context.SaveChangesAsync();

            return (true, 200, "Quotation updated and resubmitted for verification.", MapToDto(quotation));
        }
    }
}