using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;

namespace SupplierService.Services
{
    public class SupplierDashboardService : ISupplierDashboardService
    {
        private readonly SupplierDbContext _context;
        private readonly IQuotationService _quotationService;
        private readonly IDeliveryService _deliveryService;

        public SupplierDashboardService(
            SupplierDbContext context,
            IQuotationService quotationService,
            IDeliveryService deliveryService)
        {
            _context = context;
            _quotationService = quotationService;
            _deliveryService = deliveryService;
        }

        public async Task<SupplierDashboardDto> GetDashboardAsync(int supplierId, string? bearerToken)
        {
            var inventories = await _context.Inventories
                .Where(i => i.SupplierId == supplierId)
                .ToListAsync();

            int stockItems = inventories.Count;
            int lowOrOutOfStock = inventories.Count(i => i.QtyInStock <= 20);

            var quotations = await _context.Quotations
                .Where(q => q.SupplierId == supplierId)
                .ToListAsync();

            int myQuotations = quotations.Count;
            int approvedQuotations = quotations.Count(q =>
                q.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
                q.Status.Equals("OfficerApproved", StringComparison.OrdinalIgnoreCase));

            var deliveries = (await _deliveryService.GetMyDeliveriesAsync(supplierId)).ToList();
            int activeDeliveries = deliveries.Count(d =>
                !d.DeliveryStatus.Equals("Delivered", StringComparison.OrdinalIgnoreCase));

            var openRequests = await _quotationService.GetRegionalSupplyRequestsAsync(
                supplierId,
                onlyOpen: true,
                bearerToken);

            return new SupplierDashboardDto
            {
                StockItems = stockItems,
                LowOrOutOfStock = lowOrOutOfStock,
                OpenRequests = openRequests.Count,
                MyQuotations = myQuotations,
                ApprovedQuotations = approvedQuotations,
                ActiveDeliveries = activeDeliveries,
                RecentOpenRequests = openRequests
                    .Take(5)
                    .Select(r => new DashboardSupplyRequestDto
                    {
                        Id = r.Id,
                        RefNo = r.RefNo,
                        Item = r.Item,
                        Qty = r.Qty,
                        District = r.District,
                        CanQuote = r.CanQuote
                    })
                    .ToList(),
                RecentDeliveries = deliveries
                    .Take(5)
                    .Select(d => new DashboardDeliveryDto
                    {
                        Id = d.Id,
                        RefNo = d.RefNo,
                        Item = d.ItemText,
                        FarmerName = d.FarmerName,
                        DeliveryStatus = d.DeliveryStatus
                    })
                    .ToList()
            };
        }
    }
}