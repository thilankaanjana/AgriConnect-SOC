using System.Globalization;
using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services
{
    public class SupplyRequestService : ISupplyRequestService
    {
        private readonly FarmerDbContext _context;
        private const string PendingStatus = "Pending Verification";

        public SupplyRequestService(FarmerDbContext context)
        {
            _context = context;
        }

        private static bool CanChange(Supplyrequest request)
        {
            return request.Status == PendingStatus && request.OrderInfo == null;
        }

        private static object ToResponse(Supplyrequest r)
        {
            string address = string.Join(", ",
                new[] { r.DeliveryAddressLine1, r.DeliveryAddressLine2, r.DeliveryAddressLine3 }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

            string officerText = r.AssignedOfficerId.HasValue
                ? $"Officer #{r.AssignedOfficerId.Value}"
                : "";

            return new
            {
                Id = r.RequestId,
                r.FarmerId,
                RefNo = $"REQ{r.RequestId}",

                Item = r.ItemName,
                r.ItemName,

                Amount = r.RequiredQty,
                Quantity = r.RequiredQty,

                Qty = r.RequiredQty.ToString("0.##", CultureInfo.InvariantCulture) + " " + r.Unit,

                r.Unit,
                District = r.DeliveryDistrict,

                Location = address,
                DeliveryLocation = address,

                Date = r.ExpectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),

                Created = r.CreatedAt,
                r.Status,

                Officer = officerText,
                AssignedOfficer = officerText,

                Quotes = r.OrderInfo != null ? 1 : 0,

                Note = r.ReviewNote ?? "",
                ReviewNote = r.ReviewNote ?? "",

                Advice = "",

                CanChange = CanChange(r)
            };
        }

        public async Task<IEnumerable<object>> GetMyRequestsAsync(int farmerId)
        {
            var requests = await _context.Supplyrequests
                .Include(r => r.OrderInfo)
                .Where(r => r.FarmerId == farmerId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return requests.Select(ToResponse);
        }

        public async Task<object?> GetRequestByIdAsync(int id, int farmerId)
        {
            var request = await _context.Supplyrequests
                .Include(r => r.OrderInfo)
                .FirstOrDefaultAsync(r => r.RequestId == id && r.FarmerId == farmerId);

            return request == null ? null : ToResponse(request);
        }

        public async Task<(bool Success, string? ErrorMessage, object? Data)> CreateRequestAsync(int farmerId, CreateSupplyRequestDto dto)
        {
            if (dto.PreferredDate == default || dto.PreferredDate.Date < DateTime.Today)
            {
                return (false, "Preferred date cannot be in the past.", null);
            }

            if (dto.Quantity <= 0)
            {
                return (false, "Quantity must be greater than zero.", null);
            }

            var entity = new Supplyrequest
            {
                FarmerId = farmerId,
                ItemName = dto.ItemName.Trim(),
                ItemCategory = "General",
                RequiredQty = dto.Quantity,
                Unit = dto.Unit.Trim(),
                DeliveryDistrict = dto.District.Trim(),
                DeliveryAddressLine1 = dto.DeliveryLocation.Trim(),
                ExpectedDate = dto.PreferredDate.Date,
                Status = PendingStatus,
                CreatedAt = DateTime.UtcNow
            };

            _context.Supplyrequests.Add(entity);
            await _context.SaveChangesAsync();

            return (true, null, ToResponse(entity));
        }

        public async Task<(bool Success, int StatusCode, string Message, object? Data)> UpdateRequestAsync(int id, int farmerId, CreateSupplyRequestDto dto)
        {
            if (dto.PreferredDate == default || dto.PreferredDate.Date < DateTime.Today)
            {
                return (false, 400, "Preferred date cannot be in the past.", null);
            }

            var request = await _context.Supplyrequests
                .Include(r => r.OrderInfo)
                .FirstOrDefaultAsync(r => r.RequestId == id && r.FarmerId == farmerId);

            if (request == null)
            {
                return (false, 404, "Supply request not found.", null);
            }

            if (!CanChange(request))
            {
                return (false, 409, "This request cannot be edited after verification or quotation.", null);
            }

            bool districtChanged = !string.Equals(request.DeliveryDistrict, dto.District.Trim(), StringComparison.OrdinalIgnoreCase);

            request.ItemName = dto.ItemName.Trim();
            request.RequiredQty = dto.Quantity;
            request.Unit = dto.Unit.Trim();
            request.DeliveryDistrict = dto.District.Trim();
            request.DeliveryAddressLine1 = dto.DeliveryLocation.Trim();
            request.ExpectedDate = dto.PreferredDate.Date;

            if (districtChanged)
            {
                request.AssignedOfficerId = null;
            }

            await _context.SaveChangesAsync();

            return (true, 200, "Supply request updated.", ToResponse(request));
        }

        public async Task<(bool Success, int StatusCode, string Message)> DeleteRequestAsync(int id, int farmerId)
        {
            var request = await _context.Supplyrequests
                .Include(r => r.OrderInfo)
                .FirstOrDefaultAsync(r => r.RequestId == id && r.FarmerId == farmerId);

            if (request == null)
            {
                return (false, 404, "Supply request not found.");
            }

            if (!CanChange(request))
            {
                return (false, 409, "This request cannot be deleted after verification or quotation.");
            }

            _context.Supplyrequests.Remove(request);
            await _context.SaveChangesAsync();

            return (true, 204, "Deleted.");
        }
    }
}