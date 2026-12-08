using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.Models;

namespace SupplierService.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly SupplierDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public DeliveryService(SupplierDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        private static SupplierDeliveryDto MapToDto(Delivery d)
        {
            string itemText = d.Quotation?.Item != null
                ? $"{d.Quotation.Item.ItemName} ({d.Quotation.AvailableStock.ToString("0.##", CultureInfo.InvariantCulture)} {d.Quotation.Item.Unit})"
                : $"Supply Request #{d.Quotation?.RequestId ?? 0}";

            string farmerName = d.Quotation?.FarmerId.HasValue == true
                ? $"Farmer #{d.Quotation.FarmerId.Value}"
                : "Registered Farmer";

            string location = d.Quotation?.Supplier?.District ?? string.Empty;

            return new SupplierDeliveryDto
            {
                Id = d.DeliveryId,
                RefNo = $"ORD{d.OrderId}",
                FarmerName = farmerName,
                ItemText = itemText,
                Location = location,
                Price = d.Quotation?.QuotedPrice ?? 0m,
                DeliveryStatus = d.DeliveryStatus
            };
        }

        public async Task<IEnumerable<SupplierDeliveryDto>> GetMyDeliveriesAsync(int supplierId)
        {
            var deliveries = await _context.Deliveries
                .Include(d => d.Quotation)
                    .ThenInclude(q => q.Item)
                .Include(d => d.Quotation)
                    .ThenInclude(q => q.Supplier)
                .Where(d => d.Quotation.SupplierId == supplierId)
                .OrderByDescending(d => d.UpdatedAt)
                .ToListAsync();

            return deliveries.Select(MapToDto);
        }

        public async Task<SupplierDeliveryDto?> GetDeliveryByIdAsync(int deliveryId, int supplierId)
        {
            var delivery = await _context.Deliveries
                .Include(d => d.Quotation)
                    .ThenInclude(q => q.Item)
                .Include(d => d.Quotation)
                    .ThenInclude(q => q.Supplier)
                .FirstOrDefaultAsync(d => d.DeliveryId == deliveryId && d.Quotation.SupplierId == supplierId);

            return delivery == null ? null : MapToDto(delivery);
        }

        public async Task<(bool Success, int StatusCode, string Message, SupplierDeliveryDto? Data)> UpdateDeliveryStatusAsync(
            int deliveryId,
            int supplierId,
            DispatchOrderDto dto,
            string? bearerToken)
        {
            var delivery = await _context.Deliveries
                .Include(d => d.Quotation)
                    .ThenInclude(q => q.Item)
                .Include(d => d.Quotation)
                    .ThenInclude(q => q.Supplier)
                .FirstOrDefaultAsync(d => d.DeliveryId == deliveryId && d.Quotation.SupplierId == supplierId);

            if (delivery == null)
            {
                return (false, 404, "Delivery record not found for this supplier.", null);
            }

            string currentStatus = delivery.DeliveryStatus;
            string nextStatus = dto.Status.Trim();

            if (currentStatus.Equals("Delivered", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 409, "Delivery status cannot be modified after it has been marked as Delivered.", null);
            }

            bool isValidTransition =
                (currentStatus.Equals("Processing", StringComparison.OrdinalIgnoreCase) &&
                 nextStatus.Equals("Dispatched", StringComparison.OrdinalIgnoreCase)) ||
                (currentStatus.Equals("Dispatched", StringComparison.OrdinalIgnoreCase) &&
                 nextStatus.Equals("Delivered", StringComparison.OrdinalIgnoreCase)) ||
                currentStatus.Equals(nextStatus, StringComparison.OrdinalIgnoreCase);

            if (!isValidTransition)
            {
                return (false, 400, $"Invalid status transition from '{currentStatus}' to '{nextStatus}'.", null);
            }

            delivery.DeliveryStatus = nextStatus;
            delivery.UpdatedAt = DateTime.UtcNow;

            if (nextStatus.Equals("Dispatched", StringComparison.OrdinalIgnoreCase) && delivery.DispatchedDate == null)
            {
                delivery.DispatchedDate = DateTime.UtcNow;
            }
            else if (nextStatus.Equals("Delivered", StringComparison.OrdinalIgnoreCase) && delivery.DeliveredDate == null)
            {
                delivery.DeliveredDate = DateTime.UtcNow;
            }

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
                    orderId = delivery.OrderId,
                    status = nextStatus
                });

                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                await client.PatchAsync($"api/orders/{delivery.OrderId}/status", content);
            }
            catch
            {
                // Keep local delivery update intact if FarmerService is unreachable
            }

            return (true, 200, $"Delivery status updated to {nextStatus}.", MapToDto(delivery));
        }
    }
}