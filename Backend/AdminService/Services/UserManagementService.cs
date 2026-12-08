using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AdminService.Data;
using AdminService.DTOs;
using AdminService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly AdminDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IActivityLogService _activityLogService;
        private readonly PasswordHasher<Admin> _passwordHasher = new();

        public UserManagementService(
            AdminDbContext context,
            IHttpClientFactory httpClientFactory,
            IActivityLogService activityLogService)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _activityLogService = activityLogService;
        }

        private async Task<List<AdminUserDto>> FetchUsersFromServiceAsync(
            string clientName,
            string endpoint,
            string roleName,
            string? bearerToken)
        {
            var users = new List<AdminUserDto>();

            try
            {
                var client = _httpClientFactory.CreateClient(clientName);
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                var response = await client.GetAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);

                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in doc.RootElement.EnumerateArray())
                        {
                            int id = el.TryGetProperty("id", out var idProp) ? idProp.GetInt32()
                                : (el.TryGetProperty("farmerId", out var fId) ? fId.GetInt32()
                                : (el.TryGetProperty("supplierId", out var sId) ? sId.GetInt32()
                                : (el.TryGetProperty("officerId", out var oId) ? oId.GetInt32() : 0)));

                            if (id <= 0) continue;

                            string name = el.TryGetProperty("name", out var nProp) ? (nProp.GetString() ?? "")
                                : (el.TryGetProperty("companyName", out var cProp) ? (cProp.GetString() ?? "")
                                : $"{(el.TryGetProperty("firstName", out var fn) ? fn.GetString() : "")} {(el.TryGetProperty("lastName", out var ln) ? ln.GetString() : "")}".Trim());

                            string email = el.TryGetProperty("email", out var eProp) ? (eProp.GetString() ?? "") : "";
                            string contact = el.TryGetProperty("contact", out var ctProp) ? (ctProp.GetString() ?? "")
                                : (el.TryGetProperty("contactNo", out var cnProp) ? (cnProp.GetString() ?? "") : "");
                            string district = el.TryGetProperty("district", out var dProp) ? (dProp.GetString() ?? "") : "";
                            string status = el.TryGetProperty("status", out var stProp) ? (stProp.GetString() ?? "Active")
                                : (el.TryGetProperty("accountStatus", out var acProp) ? (acProp.GetString() ?? "Active") : "Active");

                            users.Add(new AdminUserDto
                            {
                                Id = id,
                                Name = string.IsNullOrWhiteSpace(name) ? $"{roleName} #{id}" : name,
                                Email = email,
                                Contact = contact,
                                District = district,
                                Role = roleName,
                                Status = status
                            });
                        }
                    }
                }
            }
            catch
            {
                // Ignore if microservice is offline
            }

            return users;
        }

        public async Task<List<AdminUserDto>> GetUsersAsync(string? role, string? bearerToken)
        {
            var allUsers = new List<AdminUserDto>();

            var admins = await _context.Admins.ToListAsync();
            allUsers.AddRange(admins.Select(a => new AdminUserDto
            {
                Id = a.AdminId,
                Name = $"{a.FirstName} {a.LastName}".Trim(),
                Email = a.Email,
                Contact = a.ContactNo,
                District = a.District ?? string.Empty,
                Role = "Admin",
                Status = a.AccountStatus
            }));

            var farmers = await FetchUsersFromServiceAsync("FarmerService", "api/farmers", "Farmer", bearerToken);
            var suppliers = await FetchUsersFromServiceAsync("SupplierService", "api/suppliers", "Supplier", bearerToken);
            var officers = await FetchUsersFromServiceAsync("OfficerService", "api/officers", "Officer", bearerToken);

            allUsers.AddRange(farmers);
            allUsers.AddRange(suppliers);
            allUsers.AddRange(officers);

            if (!string.IsNullOrWhiteSpace(role))
            {
                if (role.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    allUsers = allUsers
                        .Where(u => u.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    allUsers = allUsers
                        .Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
            }

            return allUsers
                .OrderByDescending(u => u.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                .ThenBy(u => u.Name)
                .ToList();
        }

        public async Task<(bool Success, int StatusCode, string Message, AdminUserDto? Data)> CreateUserAsync(
            int adminId,
            CreateAdminUserDto dto,
            string? bearerToken)
        {
            var adminActor = await _context.Admins.FirstOrDefaultAsync(a => a.AdminId == adminId);
            string actorName = adminActor != null ? $"{adminActor.FirstName} {adminActor.LastName}".Trim() : $"Admin #{adminId}";

            if (dto.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                string email = dto.Email.Trim().ToLower();
                string contact = dto.Contact.Trim();

                bool duplicate = await _context.Admins.AnyAsync(a =>
                    a.Email.ToLower() == email || a.ContactNo == contact);

                if (duplicate)
                {
                    return (false, 409, "An administrator with this email or mobile number already exists.", null);
                }

                var parts = dto.Name.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var newAdmin = new Admin
                {
                    FirstName = parts.Length > 0 ? parts[0] : "Admin",
                    LastName = parts.Length > 1 ? parts[1] : null,
                    Email = dto.Email.Trim(),
                    ContactNo = contact,
                    District = dto.District.Trim(),
                    AccountStatus = "Active",
                    CreatedAt = DateTime.UtcNow
                };

                newAdmin.Password = _passwordHasher.HashPassword(newAdmin, dto.Password);

                _context.Admins.Add(newAdmin);
                await _context.SaveChangesAsync();

                var createdDto = new AdminUserDto
                {
                    Id = newAdmin.AdminId,
                    Name = $"{newAdmin.FirstName} {newAdmin.LastName}".Trim(),
                    Email = newAdmin.Email,
                    Contact = newAdmin.ContactNo,
                    District = newAdmin.District ?? string.Empty,
                    Role = "Admin",
                    Status = newAdmin.AccountStatus
                };

                await _activityLogService.LogActivityAsync(
                    adminId,
                    adminId,
                    actorName,
                    "Admin",
                    "Created Admin Account",
                    $"Created administrator account for {createdDto.Name}");

                return (true, 201, "Administrator account created successfully.", createdDto);
            }

            if (dto.Role.Equals("Officer", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("OfficerService");
                    if (!string.IsNullOrWhiteSpace(bearerToken))
                    {
                        client.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", bearerToken);
                    }

                    var payload = JsonSerializer.Serialize(new
                    {
                        name = dto.Name.Trim(),
                        email = dto.Email.Trim(),
                        contact = dto.Contact.Trim(),
                        district = dto.District.Trim(),
                        password = dto.Password
                    });

                    using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("api/officers", content);
                    var responseText = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return (false, (int)response.StatusCode, $"OfficerService rejected account creation: {responseText}", null);
                    }

                    var createdDto = new AdminUserDto
                    {
                        Id = 0,
                        Name = dto.Name.Trim(),
                        Email = dto.Email.Trim(),
                        Contact = dto.Contact.Trim(),
                        District = dto.District.Trim(),
                        Role = "Officer",
                        Status = "Active"
                    };

                    await _activityLogService.LogActivityAsync(
                        adminId,
                        adminId,
                        actorName,
                        "Admin",
                        "Created Officer Account",
                        $"Created Agriculture Officer account for {createdDto.Name} ({createdDto.District})");

                    return (true, 201, "Officer account created successfully.", createdDto);
                }
                catch (Exception ex)
                {
                    return (false, 503, $"Unable to connect to OfficerService: {ex.Message}", null);
                }
            }

            return (false, 400, "Only Officer or Admin roles can be created.", null);
        }

        private static bool IsValidTransition(string currentStatus, string nextStatus)
        {
            if (currentStatus.Equals(nextStatus, StringComparison.OrdinalIgnoreCase))
                return true;

            return (currentStatus, nextStatus) switch
            {
                ("Pending", "Active") => true,
                ("Pending", "Rejected") => true,
                ("Active", "Suspended") => true,
                ("Suspended", "Active") => true,
                ("Rejected", "Active") => true,
                _ => false
            };
        }

        public async Task<(bool Success, int StatusCode, string Message, AdminUserDto? Data)> UpdateUserStatusAsync(
            int adminId,
            int targetUserId,
            UpdateUserStatusDto dto,
            string? bearerToken)
        {
            var adminActor = await _context.Admins.FirstOrDefaultAsync(a => a.AdminId == adminId);
            string actorName = adminActor != null ? $"{adminActor.FirstName} {adminActor.LastName}".Trim() : $"Admin #{adminId}";
            string nextStatus = dto.Status.Trim();

            var targetAdmin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminId == targetUserId);
            if (targetAdmin != null)
            {
                if (!IsValidTransition(targetAdmin.AccountStatus, nextStatus))
                {
                    return (false, 400, $"Invalid status transition from '{targetAdmin.AccountStatus}' to '{nextStatus}'.", null);
                }

                targetAdmin.AccountStatus = nextStatus;
                await _context.SaveChangesAsync();

                var updated = new AdminUserDto
                {
                    Id = targetAdmin.AdminId,
                    Name = $"{targetAdmin.FirstName} {targetAdmin.LastName}".Trim(),
                    Email = targetAdmin.Email,
                    Contact = targetAdmin.ContactNo,
                    District = targetAdmin.District ?? string.Empty,
                    Role = "Admin",
                    Status = targetAdmin.AccountStatus
                };

                await _activityLogService.LogActivityAsync(
                    adminId,
                    adminId,
                    actorName,
                    "Admin",
                    "Account Status Updated",
                    $"Changed Admin '{updated.Name}' status to {nextStatus}");

                return (true, 200, "User status updated successfully.", updated);
            }

            var serviceTargets = new[]
            {
                (Client: "FarmerService", Endpoint: $"api/farmers/{targetUserId}/status", Role: "Farmer"),
                (Client: "SupplierService", Endpoint: $"api/suppliers/{targetUserId}/status", Role: "Supplier"),
                (Client: "OfficerService", Endpoint: $"api/officers/{targetUserId}/status", Role: "Officer")
            };

            foreach (var target in serviceTargets)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient(target.Client);
                    if (!string.IsNullOrWhiteSpace(bearerToken))
                    {
                        client.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", bearerToken);
                    }

                    var payload = JsonSerializer.Serialize(new { status = nextStatus });
                    using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                    var response = await client.PatchAsync(target.Endpoint, content);

                    if (response.IsSuccessStatusCode)
                    {
                        await _activityLogService.LogActivityAsync(
                            adminId,
                            adminId,
                            actorName,
                            "Admin",
                            "Account Status Updated",
                            $"Changed {target.Role} #{targetUserId} status to {nextStatus}");

                        return (true, 200, $"{target.Role} account status updated to {nextStatus}.", new AdminUserDto
                        {
                            Id = targetUserId,
                            Name = $"{target.Role} #{targetUserId}",
                            Role = target.Role,
                            Status = nextStatus
                        });
                    }
                }
                catch
                {
                    // Continue checking remaining services
                }
            }

            return (false, 404, "Target user account not found across services.", null);
        }
    }
}