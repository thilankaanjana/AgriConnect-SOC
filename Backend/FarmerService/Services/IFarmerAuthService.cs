using FarmerService.DTOs;

namespace FarmerService.Services
{
    public interface IFarmerAuthService
    {
        Task<(bool Success, int StatusCode, object Payload)> RegisterAsync(RegisterFarmerDto dto);
        Task<(bool Success, int StatusCode, object Payload)> LoginAsync(LoginDto dto);
        Task<(bool Success, int StatusCode, object Payload)> VerifyOtpAsync(VerifyOtpDto dto);
    }
}