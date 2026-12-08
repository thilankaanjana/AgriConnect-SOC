using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.DTOs;

namespace OfficerService.Services
{
    public class ComplianceService : IComplianceService
    {
        private readonly OfficerDbContext _context;
        private readonly IVerificationService _verificationService;

        public ComplianceService(OfficerDbContext context, IVerificationService verificationService)
        {
            _context = context;
            _verificationService = verificationService;
        }

        public async Task<ComplianceStatsDto> GetComplianceSummaryAsync(int officerId, string? bearerToken)
        {
            var approvals = await _context.Approvals
                .Where(a => a.OfficerId == officerId)
                .ToListAsync();

            var assignedRequests = await _verificationService.GetAssignedRequestsAsync(officerId, bearerToken);
            var assignedQuotations = await _verificationService.GetAssignedQuotationsAsync(officerId, bearerToken);

            int pendingRequests = assignedRequests.Count(r =>
                r.Status.Equals("Pending Verification", StringComparison.OrdinalIgnoreCase));

            int pendingQuotations = assignedQuotations.Count(q =>
                q.Status.Equals("Pending Verification", StringComparison.OrdinalIgnoreCase));

            return new ComplianceStatsDto
            {
                ItemsReviewed = approvals.Count,
                AwaitingReview = pendingRequests + pendingQuotations,
                Approved = approvals.Count(a => a.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase)),
                Rejected = approvals.Count(a => a.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
            };
        }

        public async Task<List<VerificationHistoryDto>> GetVerificationHistoryAsync(int officerId)
        {
            var approvals = await _context.Approvals
                .Where(a => a.OfficerId == officerId)
                .OrderByDescending(a => a.ActionDate)
                .ThenByDescending(a => a.ApprovalId)
                .ToListAsync();

            return approvals.Select(a =>
            {
                bool isQuotation = a.VerificationType.Equals("Quotation", StringComparison.OrdinalIgnoreCase);
                string referenceCode = isQuotation && a.QuotationId.HasValue
                    ? $"QUO{a.QuotationId.Value}"
                    : $"REQ{a.RequestId}";

                return new VerificationHistoryDto
                {
                    Id = a.ApprovalId,
                    Created = a.ActionDate,
                    Type = isQuotation ? "Quotation" : "Supply Request",
                    Ref = referenceCode,
                    Decision = a.Status,
                    Passed = a.PassedChecks,
                    Total = a.TotalChecks,
                    Note = a.Remarks ?? string.Empty
                };
            }).ToList();
        }

        public async Task<List<SupplierComplianceDto>> GetSupplierComplianceAsync(int officerId, string? bearerToken)
        {
            var quotations = await _verificationService.GetAssignedQuotationsAsync(officerId, bearerToken);

            var grouped = quotations
                .GroupBy(q => q.Supplier)
                .Select((group, index) =>
                {
                    int total = group.Count();
                    int approved = group.Count(q =>
                        q.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
                        q.Status.Equals("Selected", StringComparison.OrdinalIgnoreCase) ||
                        q.Status.Equals("Not Selected", StringComparison.OrdinalIgnoreCase));

                    int rejected = group.Count(q =>
                        q.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase));

                    int waiting = group.Count(q =>
                        q.Status.Equals("Pending Verification", StringComparison.OrdinalIgnoreCase));

                    int decided = approved + rejected;
                    string rate = decided == 0
                        ? "-"
                        : $"{Math.Round((double)approved / decided * 100)}%";

                    return new SupplierComplianceDto
                    {
                        SupplierId = index + 1,
                        Supplier = group.Key,
                        Total = total,
                        Approved = approved,
                        Rejected = rejected,
                        Waiting = waiting,
                        Rate = rate
                    };
                })
                .OrderBy(s => s.Supplier)
                .ToList();

            return grouped;
        }

        public async Task<ComplianceDashboardDto> GetComplianceDashboardAsync(int officerId, string? bearerToken)
        {
            var stats = await GetComplianceSummaryAsync(officerId, bearerToken);
            var history = await GetVerificationHistoryAsync(officerId);
            var suppliers = await GetSupplierComplianceAsync(officerId, bearerToken);

            return new ComplianceDashboardDto
            {
                Stats = stats,
                VerificationHistory = history,
                SupplierCompliance = suppliers
            };
        }
    }
}