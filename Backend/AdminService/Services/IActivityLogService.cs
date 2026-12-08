using AdminService.DTOs;

namespace AdminService.Services
{
    public interface IActivityLogService
    {
        Task<ActivityLogPageDto> GetActivityLogAsync(string? role, int page, int pageSize);
        Task<List<ActivityLogEntryDto>> GetRecentActivitiesAsync(int limit);
        Task LogActivityAsync(int? adminId, int userId, string actorName, string userRole, string actionType, string? details = null);
    }
}