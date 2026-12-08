using AdminService.DTOs;

namespace AdminService.Services
{
    public interface IAdminAuthService
    {
        Task<(bool Success, int StatusCode, object Payload)> LoginAsync(LoginDto dto);
        Task<(bool Success, int StatusCode, object Payload)> VerifyOtpAsync(VerifyOtpDto dto);
        Task<(bool Success, int StatusCode, object Payload)> ResendOtpAsync(Guid challengeId);
        Task<(bool Success, int StatusCode, object Payload)> ChangePasswordAsync(int adminId, ChangePasswordDto dto);
    }
}