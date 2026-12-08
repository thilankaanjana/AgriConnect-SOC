using AdminService.DTOs;

namespace AdminService.Services
{
    public interface IUserManagementService
    {
        Task<List<AdminUserDto>> GetUsersAsync(string? role, string? bearerToken);
        Task<(bool Success, int StatusCode, string Message, AdminUserDto? Data)> CreateUserAsync(
            int adminId,
            CreateAdminUserDto dto,
            string? bearerToken);
        Task<(bool Success, int StatusCode, string Message, AdminUserDto? Data)> UpdateUserStatusAsync(
            int adminId,
            int targetUserId,
            UpdateUserStatusDto dto,
            string? bearerToken);
    }
}