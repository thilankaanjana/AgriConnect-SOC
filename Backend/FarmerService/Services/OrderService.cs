using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services
{
    public class OrderService : IOrderService
    {
        private readonly FarmerDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public OrderService(FarmerDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        private static OrderDto MapToDto(OrderInfo o)
        {
            string address = o.Request != null
                ? string.Join(", ", new[] { o.Request.DeliveryAddressLine1, o.Request.DeliveryAddressLine2, o.Request.DeliveryAddressLine3 }
                    .Where(s => !string.IsNullOrWhiteSpace(s)))
                : "";

            string qtyText = o.Request != null
                ? $"{o.Request.RequiredQty.ToString("0.##", CultureInfo.InvariantCulture)} {o.Request.Unit}"
                : "";

            string farmerName = o.Request?.Farmer != null
                ? $"{o.Request.Farmer.FirstName} {o.Request.Farmer.LastName}".Trim()
                : "";

            return new OrderDto
            {
                Id = o.OrderId,
                QuoteId = o.QuotationId,
                RequestId = o.RequestId,
                FarmerId = o.Request?.FarmerId ?? 0,
                FarmerName = farmerName,
                SupplierId = o.SupplierId,
                Supplier = $"Supplier #{o.SupplierId}",
                Item = o.Request?.ItemName ?? "",
                Qty = qtyText,
                Location = address,
                Price = o.TotalAmount,
                Created = o.OrderDate,
                DeliveryStatus = o.OrderStatus ?? "Processing",
                RefNo = $"ORD{o.OrderId}",
                RequestRef = $"REQ{o.RequestId}"
            };
        }

        public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int farmerId)
        {
            var orders = await _context.OrderInfos
                .Include(o => o.Request)
                .ThenInclude(r => r.Farmer)
                .Where(o => o.Request.FarmerId == farmerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapToDto);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id, int farmerId)
        {
            var order = await _context.OrderInfos
                .Include(o => o.Request)
                .ThenInclude(r => r.Farmer)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.Request.FarmerId == farmerId);

            return order == null ? null : MapToDto(order);
        }

        public async Task<(bool Success, int StatusCode, string Message, OrderDto? Data)> ConfirmOrderAsync(
            int farmerId,
            CreateOrderDto dto,
            string? bearerToken)
        {
            var request = await _context.Supplyrequests
                .Include(r => r.Farmer)
                .FirstOrDefaultAsync(r => r.RequestId == dto.SupplyRequestId && r.FarmerId == farmerId);

            if (request == null)
            {
                return (false, 404, "Supply request not found for this farmer.", null);
            }

            bool alreadyOrdered = await _context.OrderInfos
                .AnyAsync(o => o.RequestId == dto.SupplyRequestId || o.QuotationId == dto.QuotationId);

            if (alreadyOrdered)
            {
                return (false, 409, "An order has already been confirmed for this request or quotation.", null);
            }

            int supplierId = 1;
            decimal quotedPrice = 0;

            try
            {
                var client = _httpClientFactory.CreateClient("SupplierService");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                var response = await client.GetAsync($"api/quotations/{dto.QuotationId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("status", out var statusProp))
                    {
                        string status = statusProp.GetString() ?? "";
                        if (!status.Equals("Approved", StringComparison.OrdinalIgnoreCase) &&
                            !status.Equals("OfficerApproved", StringComparison.OrdinalIgnoreCase))
                        {
                            return (false, 400, "Quotation must be approved by an Officer before confirming the order.", null);
                        }
                    }

                    if (root.TryGetProperty("supplierId", out var supProp))
                    {
                        supplierId = supProp.GetInt32();
                    }

                    if (root.TryGetProperty("price", out var priceProp) || root.TryGetProperty("quotedPrice", out priceProp))
                    {
                        quotedPrice = priceProp.GetDecimal();
                    }
                }
            }
            catch
            {
                // Fallback when SupplierService endpoint is unavailable
            }

            var order = new OrderInfo
            {
                RequestId = dto.SupplyRequestId,
                QuotationId = dto.QuotationId,
                SupplierId = supplierId,
                TotalAmount = quotedPrice,
                OrderStatus = "Processing",
                OrderDate = DateTime.UtcNow
            };

            request.Status = "Order Confirmed";

            _context.OrderInfos.Add(order);
            await _context.SaveChangesAsync();

            // tell SupplierService to create the delivery row
            try
            {
                var supplierClient = _httpClientFactory.CreateClient("SupplierService");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    supplierClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }
                var body = new StringContent(
                    JsonSerializer.Serialize(new { quotationId = dto.QuotationId, orderId = order.OrderId }),
                    System.Text.Encoding.UTF8, "application/json");
                await supplierClient.PostAsync("api/deliveries/from-order", body);
            }
            catch
            {
                // order is saved even if SupplierService is offline
            }

            order.Request = request;
            return (true, 201, "Order confirmed successfully.", MapToDto(order));
        }
    }
}