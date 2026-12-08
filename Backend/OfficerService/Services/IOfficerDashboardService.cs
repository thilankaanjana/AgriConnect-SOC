using OfficerService.DTOs;

namespace OfficerService.Services
{
    public interface IOfficerDashboardService
    {
        Task<OfficerDashboardDto> GetDashboardAsync(int officerId, string? bearerToken);
    }
}