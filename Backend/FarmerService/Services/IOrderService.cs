using FarmerService.DTOs;

namespace FarmerService.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int farmerId);
        Task<OrderDto?> GetOrderByIdAsync(int id, int farmerId);
        Task<(bool Success, int StatusCode, string Message, OrderDto? Data)> ConfirmOrderAsync(int farmerId, CreateOrderDto dto, string? bearerToken);
    }
}