using AdminService.Data;
using AdminService.DTOs;
using AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly AdminDbContext _context;

        public ActivityLogService(AdminDbContext context)
        {
            _context = context;
        }

        private static string MapFilterRoleToDbRole(string role)
        {
            return role switch
            {
                "Agriculture Officer" => "Officer",
                "Administrator" => "Admin",
                _ => role
            };
        }

        private static string MapDbRoleToDisplayRole(string dbRole)
        {
            return dbRole switch
            {
                "Officer" => "Agriculture Officer",
                "Admin" => "Administrator",
                _ => dbRole
            };
        }

        public async Task<ActivityLogPageDto> GetActivityLogAsync(string? role, int page, int pageSize)
        {
            var query = _context.Auditlogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(role))
            {
                string mappedRole = MapFilterRoleToDbRole(role.Trim());
                query = query.Where(a =>
                    a.UserRole == role.Trim() ||
                    a.UserRole == mappedRole);
            }

            int totalCount = await query.CountAsync();
            int totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize);

            var records = await query
                .OrderByDescending(a => a.Timestamp)
                .ThenByDescending(a => a.LogId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var entries = records.Select(r => new ActivityLogEntryDto
            {
                Id = r.LogId,
                Created = r.Timestamp,
                User = r.ActorName,
                Role = MapDbRoleToDisplayRole(r.UserRole),
                Action = string.IsNullOrWhiteSpace(r.Details)
                    ? r.ActionType
                    : $"{r.ActionType}: {r.Details}"
            }).ToList();

            return new ActivityLogPageDto
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                SelectedRole = role ?? string.Empty,
                Entries = entries
            };
        }

        public async Task<List<ActivityLogEntryDto>> GetRecentActivitiesAsync(int limit)
        {
            var records = await _context.Auditlogs
                .OrderByDescending(a => a.Timestamp)
                .ThenByDescending(a => a.LogId)
                .Take(limit)
                .ToListAsync();

            return records.Select(r => new ActivityLogEntryDto
            {
                Id = r.LogId,
                Created = r.Timestamp,
                User = r.ActorName,
                Role = MapDbRoleToDisplayRole(r.UserRole),
                Action = string.IsNullOrWhiteSpace(r.Details)
                    ? r.ActionType
                    : $"{r.ActionType}: {r.Details}"
            }).ToList();
        }

        public async Task LogActivityAsync(
            int? adminId,
            int userId,
            string actorName,
            string userRole,
            string actionType,
            string? details = null)
        {
            var log = new Auditlog
            {
                AdminId = adminId,
                UserId = userId,
                ActorName = string.IsNullOrWhiteSpace(actorName) ? "System" : actorName.Trim(),
                UserRole = string.IsNullOrWhiteSpace(userRole) ? "System" : userRole.Trim(),
                ActionType = actionType.Trim(),
                Details = string.IsNullOrWhiteSpace(details) ? null : details.Trim(),
                Timestamp = DateTime.UtcNow
            };

            _context.Auditlogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}