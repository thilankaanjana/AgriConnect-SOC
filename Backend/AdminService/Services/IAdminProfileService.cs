using AdminService.DTOs;

namespace AdminService.Services
{
    public interface IAdminProfileService
    {
        Task<AdminProfileDto?> GetMyProfileAsync(int adminId);
        Task<(bool Success, int StatusCode, string Message, AdminProfileDto? Data)> UpdateMyProfileAsync(int adminId, UpdateAdminProfileDto dto);
    }
}