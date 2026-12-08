using OfficerService.DTOs;

namespace OfficerService.Services
{
    public interface IRecommendationService
    {
        Task<List<OfficerRequestOptionDto>> GetAssignedRequestsAsync(int officerId, string? bearerToken);
        Task<List<RecommendationDto>> GetMyRecommendationsAsync(int officerId);
        Task<(bool Success, int StatusCode, string Message, RecommendationDto? Data)> CreateRecommendationAsync(
            int officerId,
            CreateRecommendationDto dto,
            string? bearerToken);
    }
}