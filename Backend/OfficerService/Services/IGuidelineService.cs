using OfficerService.DTOs;

namespace OfficerService.Services
{
    public interface IGuidelineService
    {
        Task<List<GuidelineDto>> GetGuidelinesAsync(int? limit = null);
        Task<GuidelineDto?> GetGuidelineByIdAsync(int id);
        Task<(bool Success, int StatusCode, string Message, GuidelineDto? Data)> PublishGuidelineAsync(int officerId, CreateGuidelineDto dto);
        Task<(bool Success, int StatusCode, string Message, GuidelineDto? Data)> UpdateGuidelineAsync(int id, int officerId, CreateGuidelineDto dto);
        Task<(bool Success, int StatusCode, string Message)> DeleteGuidelineAsync(int id, int officerId);
    }
}