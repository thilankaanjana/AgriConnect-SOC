using SupplierService.DTOs;

namespace SupplierService.Services
{
    public interface ISupplierDashboardService
    {
        Task<SupplierDashboardDto> GetDashboardAsync(int supplierId, string? bearerToken);
    }
}