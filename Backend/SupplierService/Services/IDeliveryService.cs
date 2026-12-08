using SupplierService.DTOs;

namespace SupplierService.Services
{
    public interface IDeliveryService
    {
        Task<IEnumerable<SupplierDeliveryDto>> GetMyDeliveriesAsync(int supplierId);
        Task<SupplierDeliveryDto?> GetDeliveryByIdAsync(int deliveryId, int supplierId);
        Task<(bool Success, int StatusCode, string Message, SupplierDeliveryDto? Data)> UpdateDeliveryStatusAsync(
            int deliveryId,
            int supplierId,
            DispatchOrderDto dto,
            string? bearerToken);
    }
}