using OfficerService.DTOs;

namespace OfficerService.Services
{
    public interface IOfficerProfileService
    {
        Task<(bool Success, int StatusCode, string Message, OfficerProfileDto? Data)> CreateOfficerAsync(RegisterOfficerDto dto);
        Task<OfficerProfileDto?> GetMyProfileAsync(int officerId);
        Task<(bool Success, int StatusCode, string Message, OfficerProfileDto? Data)> UpdateMyProfileAsync(int officerId, UpdateOfficerProfileDto dto);
    }
}