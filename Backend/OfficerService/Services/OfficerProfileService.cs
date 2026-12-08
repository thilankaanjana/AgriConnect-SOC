using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.DTOs;
using OfficerService.Models;

namespace OfficerService.Services
{
    public class OfficerProfileService : IOfficerProfileService
    {
        private readonly OfficerDbContext _context;
        private readonly PasswordHasher<Officer> _passwordHasher = new();

        public OfficerProfileService(OfficerDbContext context)
        {
            _context = context;
        }

        private static OfficerProfileDto MapToDto(Officer officer)
        {
            string fullName = $"{officer.FirstName} {officer.LastName}".Trim();

            return new OfficerProfileDto
            {
                Id = officer.OfficerId.ToString(),
                Name = fullName,
                Email = officer.Email,
                Contact = officer.ContactNo,
                Address = officer.AddressLine1 ?? string.Empty,
                District = officer.District,
                Role = "Officer",
                Status = officer.AccountStatus
            };
        }

        private static (string FirstName, string? LastName) SplitName(string fullName)
        {
            var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return ("Officer", null);
            }
            if (parts.Length == 1)
            {
                return (parts[0], null);
            }
            return (parts[0], parts[1]);
        }

        public async Task<(bool Success, int StatusCode, string Message, OfficerProfileDto? Data)> CreateOfficerAsync(
            RegisterOfficerDto dto)
        {
            string email = dto.Email.Trim().ToLower();
            string contact = dto.Contact.Trim();

            bool duplicateExists = await _context.Officers.AnyAsync(o =>
                o.Email.ToLower() == email || o.ContactNo == contact);

            if (duplicateExists)
            {
                return (false, 409, "An officer account with this email or mobile number already exists.", null);
            }

            var (firstName, lastName) = SplitName(dto.Name);

            var officer = new Officer
            {
                FirstName = firstName,
                LastName = lastName,
                Email = dto.Email.Trim(),
                ContactNo = contact,
                District = dto.District.Trim(),
                AccountStatus = "Active",
                CreatedAt = DateTime.UtcNow
            };

            officer.Password = _passwordHasher.HashPassword(officer, dto.Password);

            _context.Officers.Add(officer);
            await _context.SaveChangesAsync();

            return (true, 201, "Officer account created successfully.", MapToDto(officer));
        }

        public async Task<OfficerProfileDto?> GetMyProfileAsync(int officerId)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            return officer == null ? null : MapToDto(officer);
        }

        public async Task<(bool Success, int StatusCode, string Message, OfficerProfileDto? Data)> UpdateMyProfileAsync(
            int officerId,
            UpdateOfficerProfileDto dto)
        {
            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == officerId);
            if (officer == null)
            {
                return (false, 404, "Officer account not found.", null);
            }

            if (!officer.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 403, "Inactive officer accounts cannot be updated.", null);
            }

            string contact = dto.Contact.Trim();
            bool phoneInUse = await _context.Officers.AnyAsync(o =>
                o.OfficerId != officerId && o.ContactNo == contact);

            if (phoneInUse)
            {
                return (false, 409, "Mobile number is already registered to another officer.", null);
            }

            var (firstName, lastName) = SplitName(dto.Name);

            officer.FirstName = firstName;
            officer.LastName = lastName;
            officer.ContactNo = contact;
            officer.AddressLine1 = dto.Address.Trim();
            officer.District = dto.District.Trim();

            await _context.SaveChangesAsync();

            return (true, 200, "Officer profile updated successfully.", MapToDto(officer));
        }
    }
}