using SupplierService.DTOs;

namespace SupplierService.Services
{
    public interface ISupplierAuthService
    {
        Task<(bool Success, int StatusCode, object Payload)> RegisterAsync(RegisterSupplierDto dto);
        Task<(bool Success, int StatusCode, object Payload)> LoginAsync(LoginDto dto);
        Task<(bool Success, int StatusCode, object Payload)> VerifyOtpAsync(VerifyOtpDto dto);
    }
}