using AdminService.DTOs;

namespace AdminService.Services
{
    public interface IAdminDashboardService
    {
        Task<AdminDashboardDto> GetDashboardAsync(string? bearerToken);
    }
}