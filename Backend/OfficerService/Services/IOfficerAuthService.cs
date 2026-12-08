using OfficerService.DTOs;

namespace OfficerService.Services
{
    public interface IOfficerAuthService
    {
        Task<(bool Success, int StatusCode, object Payload)> LoginAsync(LoginDto dto);
        Task<(bool Success, int StatusCode, object Payload)> VerifyOtpAsync(VerifyOtpDto dto);
        Task<(bool Success, int StatusCode, object Payload)> ResendOtpAsync(string contact);
    }
}