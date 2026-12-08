using AdminService.Data;
using AdminService.DTOs;
using AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services
{
    public class AdminProfileService : IAdminProfileService
    {
        private readonly AdminDbContext _context;
        private readonly IActivityLogService _activityLogService;

        public AdminProfileService(AdminDbContext context, IActivityLogService activityLogService)
        {
            _context = context;
            _activityLogService = activityLogService;
        }

        private static AdminProfileDto MapToDto(Admin admin)
        {
            string fullName = $"{admin.FirstName} {admin.LastName}".Trim();

            return new AdminProfileDto
            {
                Id = admin.AdminId.ToString(),
                Name = fullName,
                Email = admin.Email,
                Contact = admin.ContactNo,
                Address = admin.Address ?? string.Empty,
                District = admin.District ?? string.Empty,
                Role = "Admin",
                Status = admin.AccountStatus
            };
        }

        private static (string FirstName, string? LastName) SplitName(string fullName)
        {
            var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return ("Admin", null);
            }
            if (parts.Length == 1)
            {
                return (parts[0], null);
            }
            return (parts[0], parts[1]);
        }

        public async Task<AdminProfileDto?> GetMyProfileAsync(int adminId)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminId == adminId);
            if (admin == null || !admin.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return MapToDto(admin);
        }

        public async Task<(bool Success, int StatusCode, string Message, AdminProfileDto? Data)> UpdateMyProfileAsync(
            int adminId,
            UpdateAdminProfileDto dto)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminId == adminId);
            if (admin == null)
            {
                return (false, 404, "Admin account not found.", null);
            }

            if (!admin.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 403, "Inactive administrator accounts cannot be updated.", null);
            }

            string contact = dto.Contact.Trim();
            bool phoneInUse = await _context.Admins.AnyAsync(a =>
                a.AdminId != adminId && a.ContactNo == contact);

            if (phoneInUse)
            {
                return (false, 409, "Mobile number is already registered to another administrator.", null);
            }

            var (firstName, lastName) = SplitName(dto.Name);

            admin.FirstName = firstName;
            admin.LastName = lastName;
            admin.ContactNo = contact;
            admin.Address = dto.Address?.Trim() ?? string.Empty;
            admin.District = dto.District.Trim();

            await _context.SaveChangesAsync();

            var profile = MapToDto(admin);

            await _activityLogService.LogActivityAsync(
                adminId,
                adminId,
                profile.Name,
                "Admin",
                "Profile Updated",
                "Administrator updated personal profile details");

            return (true, 200, "Admin profile updated successfully.", profile);
        }
    }
}