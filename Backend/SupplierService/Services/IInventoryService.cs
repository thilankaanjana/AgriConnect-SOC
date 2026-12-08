using SupplierService.DTOs;

namespace SupplierService.Services
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryItemDto>> GetMyInventoryAsync(int supplierId);
        Task<InventoryItemDto?> GetInventoryByIdAsync(int id, int supplierId);
        Task<(bool Success, int StatusCode, string Message, InventoryItemDto? Data)> CreateInventoryAsync(int supplierId, CreateInventoryItemDto dto);
        Task<(bool Success, int StatusCode, string Message, InventoryItemDto? Data)> UpdateInventoryAsync(int id, int supplierId, UpdateInventoryItemDto dto);
        Task<(bool Success, int StatusCode, string Message)> DeleteInventoryAsync(int id, int supplierId);
        Task<IEnumerable<StockMovementDto>> GetStockHistoryAsync(int supplierId);
        Task<IEnumerable<SupplierStockItemDto>> GetSupplierStockForFarmersAsync(string? search, string? district);
    }
}