using SupplierService.DTOs;

namespace SupplierService.Services
{
    public interface IQuotationService
    {
        Task<List<SupplierSupplyRequestDto>> GetRegionalSupplyRequestsAsync(int supplierId, bool onlyOpen, string? bearerToken);
        Task<IEnumerable<SupplierQuotationDto>> GetMyQuotationsAsync(int supplierId);
        Task<IEnumerable<SupplierQuotationDto>> GetQuotationsByRequestIdAsync(int requestId);
        Task<SupplierQuotationDto?> GetQuotationByIdAsync(int quotationId, int? supplierId = null);
        Task<(bool Success, int StatusCode, string Message, SupplierQuotationDto? Data)> CreateQuotationAsync(
            int supplierId,
            CreateQuotationDto dto,
            string? bearerToken);
        Task<(bool Success, int StatusCode, string Message, SupplierQuotationDto? Data)> UpdateQuotationAsync(
            int quotationId,
            int supplierId,
            UpdateQuotationDto dto);
    }
}