using System.Net.Http.Headers;
using System.Text.Json;
using AdminService.Data;
using AdminService.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services
{
    public class NotificationService : INotificationService
    {
        private readonly AdminDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public NotificationService(AdminDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        private string? GetTargetServiceName(string role)
        {
            return role switch
            {
                "Farmer" => "FarmerService",
                "Supplier" => "SupplierService",
                "Officer" => "OfficerService",
                _ => null
            };
        }

        public async Task<List<NotificationDto>> GetMyNotificationsAsync(
            int userId,
            string role,
            int? limit,
            string? bearerToken)
        {
            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                var query = _context.AdminNotifications
                    .Where(n => n.AdminId == userId)
                    .OrderByDescending(n => n.CreatedAt)
                    .ThenByDescending(n => n.NotificationId);

                var records = limit.HasValue
                    ? await query.Take(limit.Value).ToListAsync()
                    : await query.ToListAsync();

                return records.Select(n => new NotificationDto
                {
                    Id = n.NotificationId,
                    Text = string.IsNullOrWhiteSpace(n.Title) ? n.Message : $"{n.Title}: {n.Message}",
                    Link = n.Link ?? string.Empty,
                    Created = n.CreatedAt,
                    Read = n.IsRead
                }).ToList();
            }

            string? serviceName = GetTargetServiceName(role);
            if (serviceName != null)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient(serviceName);
                    if (!string.IsNullOrWhiteSpace(bearerToken))
                    {
                        client.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", bearerToken);
                    }

                    string url = limit.HasValue ? $"api/notifications?limit={limit.Value}" : "api/notifications";
                    var response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var items = JsonSerializer.Deserialize<List<NotificationDto>>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        if (items != null)
                        {
                            return items;
                        }
                    }
                }
                catch
                {
                    // Return empty list if downstream service does not expose notifications endpoint
                }
            }

            return new List<NotificationDto>();
        }

        public async Task<NotificationCountDto> GetUnreadCountAsync(
            int userId,
            string role,
            string? bearerToken)
        {
            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                int unread = await _context.AdminNotifications
                    .CountAsync(n => n.AdminId == userId && !n.IsRead);

                return new NotificationCountDto { UnreadCount = unread };
            }

            var list = await GetMyNotificationsAsync(userId, role, null, bearerToken);
            return new NotificationCountDto
            {
                UnreadCount = list.Count(n => !n.Read)
            };
        }

        public async Task<NotificationCountDto> MarkNotificationsReadAsync(
            int userId,
            string role,
            string? bearerToken)
        {
            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                var unreadItems = await _context.AdminNotifications
                    .Where(n => n.AdminId == userId && !n.IsRead)
                    .ToListAsync();

                foreach (var item in unreadItems)
                {
                    item.IsRead = true;
                }

                await _context.SaveChangesAsync();
                return new NotificationCountDto { UnreadCount = 0 };
            }

            string? serviceName = GetTargetServiceName(role);
            if (serviceName != null)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient(serviceName);
                    if (!string.IsNullOrWhiteSpace(bearerToken))
                    {
                        client.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", bearerToken);
                    }

                    await client.PatchAsync("api/notifications/mark-read", null);
                }
                catch
                {
                    // Ignore if downstream service is unreachable
                }
            }

            return new NotificationCountDto { UnreadCount = 0 };
        }
    }
}