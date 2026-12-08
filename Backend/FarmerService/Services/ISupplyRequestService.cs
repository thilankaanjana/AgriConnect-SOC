using FarmerService.DTOs;

namespace FarmerService.Services
{
    public interface ISupplyRequestService
    {
        Task<IEnumerable<object>> GetMyRequestsAsync(int farmerId);
        Task<object?> GetRequestByIdAsync(int id, int farmerId);
        Task<(bool Success, string? ErrorMessage, object? Data)> CreateRequestAsync(int farmerId, CreateSupplyRequestDto dto);
        Task<(bool Success, int StatusCode, string Message, object? Data)> UpdateRequestAsync(int id, int farmerId, CreateSupplyRequestDto dto);
        Task<(bool Success, int StatusCode, string Message)> DeleteRequestAsync(int id, int farmerId);
    }
}