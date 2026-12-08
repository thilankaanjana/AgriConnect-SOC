using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.DTOs;

namespace OfficerService.Services
{
    public class OfficerDashboardService : IOfficerDashboardService
    {
        private readonly OfficerDbContext _context;
        private readonly IVerificationService _verificationService;

        public OfficerDashboardService(OfficerDbContext context, IVerificationService verificationService)
        {
            _context = context;
            _verificationService = verificationService;
        }

        public async Task<OfficerDashboardDto> GetDashboardAsync(int officerId, string? bearerToken)
        {
            var requests = await _verificationService.GetAssignedRequestsAsync(officerId, bearerToken);
            var quotations = await _verificationService.GetAssignedQuotationsAsync(officerId, bearerToken);

            var pendingRequests = requests
                .Where(r => r.Status.Equals("Pending Verification", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var pendingQuotations = quotations
                .Where(q => q.Status.Equals("Pending Verification", StringComparison.OrdinalIgnoreCase))
                .ToList();

            int approvedRequests = requests.Count(r =>
                r.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
                r.Status.Equals("Order Confirmed", StringComparison.OrdinalIgnoreCase));

            int approvedQuotations = quotations.Count(q =>
                q.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
                q.Status.Equals("Selected", StringComparison.OrdinalIgnoreCase) ||
                q.Status.Equals("Not Selected", StringComparison.OrdinalIgnoreCase));

            int rejectedItems =
                requests.Count(r => r.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase)) +
                quotations.Count(q => q.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase));

            int recommendationCount = await _context.Advisories
                .CountAsync(a => a.OfficerId == officerId && a.AdvisoryType == "Recommendation");

            return new OfficerDashboardDto
            {
                PendingRequests = pendingRequests.Count,
                PendingQuotations = pendingQuotations.Count,
                ApprovedItems = approvedRequests + approvedQuotations,
                RejectedItems = rejectedItems,
                Recommendations = recommendationCount,
                PendingRequestItems = pendingRequests
                    .Take(5)
                    .Select(r => new DashboardPendingRequestDto
                    {
                        Id = r.Id,
                        RefNo = r.RefNo,
                        Item = r.Item,
                        Qty = r.Qty,
                        Farmer = r.Farmer,
                        District = r.District,
                        Status = r.Status
                    })
                    .ToList(),
                PendingQuotationItems = pendingQuotations
                    .Take(5)
                    .Select(q => new DashboardPendingQuotationDto
                    {
                        Id = q.Id,
                        RequestId = q.RequestId,
                        RefNo = q.RefNo,
                        RequestRef = q.RequestRef,
                        Supplier = q.Supplier,
                        Price = q.Price,
                        Status = q.Status
                    })
                    .ToList()
            };
        }
    }
}