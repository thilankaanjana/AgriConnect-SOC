using AdminService.DTOs;

namespace AdminService.Services
{
    public interface IAnalyticsService
    {
        Task<AdminAnalyticsDto> GetAnalyticsAsync(string? bearerToken);
        Task<AnalyticsSummaryDto> GetSummaryAsync(string? bearerToken);
        Task<List<AnalyticsCountDto>> GetUsersByRoleAsync(string? bearerToken);
        Task<List<AnalyticsCountDto>> GetRequestsByStatusAsync(string? bearerToken);
        Task<List<AnalyticsCountDto>> GetQuotationsByStatusAsync(string? bearerToken);
        Task<List<AnalyticsCountDto>> GetDeliveriesAsync(string? bearerToken);
        Task<List<AnalyticsCountDto>> GetRequestsByDistrictAsync(string? bearerToken);
        Task<MarketplaceAnalyticsDto> GetMarketplaceAnalyticsAsync(string? bearerToken);
    }
}