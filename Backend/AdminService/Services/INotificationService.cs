using AdminService.DTOs;

namespace AdminService.Services
{
    public interface INotificationService
    {
        Task<List<NotificationDto>> GetMyNotificationsAsync(int userId, string role, int? limit, string? bearerToken);
        Task<NotificationCountDto> GetUnreadCountAsync(int userId, string role, string? bearerToken);
        Task<NotificationCountDto> MarkNotificationsReadAsync(int userId, string role, string? bearerToken);
    }
}