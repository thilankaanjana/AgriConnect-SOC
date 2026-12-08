using AdminService.DTOs;

namespace AdminService.Services
{
    public interface ITransactionMonitoringService
    {
        Task<TransactionsPageDto> GetTransactionsAsync(string? type, string? bearerToken);
        Task<TransactionSummaryDto> GetTransactionSummaryAsync(string? bearerToken);
    }
}