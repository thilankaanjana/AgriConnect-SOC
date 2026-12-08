using OfficerService.DTOs;

namespace OfficerService.Services
{
    public interface IComplianceService
    {
        Task<ComplianceDashboardDto> GetComplianceDashboardAsync(int officerId, string? bearerToken);
        Task<ComplianceStatsDto> GetComplianceSummaryAsync(int officerId, string? bearerToken);
        Task<List<VerificationHistoryDto>> GetVerificationHistoryAsync(int officerId);
        Task<List<SupplierComplianceDto>> GetSupplierComplianceAsync(int officerId, string? bearerToken);
    }
}