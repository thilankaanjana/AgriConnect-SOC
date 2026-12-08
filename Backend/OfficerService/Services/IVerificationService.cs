using OfficerService.DTOs;

namespace OfficerService.Services
{
    public interface IVerificationService
    {
        Task<List<VerificationRequestDto>> GetAssignedRequestsAsync(int officerId, string? bearerToken);
        Task<VerificationRequestDto?> GetRequestDetailsAsync(int officerId, int requestId, string? bearerToken);
        Task<List<VerificationQuotationDto>> GetAssignedQuotationsAsync(int officerId, string? bearerToken);
        Task<VerificationQuotationDto?> GetQuotationDetailsAsync(int officerId, int quotationId, string? bearerToken);
        Task<(bool Success, int StatusCode, string Message)> ReviewRequestAsync(
            int officerId,
            int requestId,
            VerificationDecisionDto dto,
            string? bearerToken);
        Task<(bool Success, int StatusCode, string Message)> ReviewQuotationAsync(
            int officerId,
            int quotationId,
            VerificationDecisionDto dto,
            string? bearerToken);
    }
}