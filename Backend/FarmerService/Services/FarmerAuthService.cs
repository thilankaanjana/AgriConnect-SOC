using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;

namespace FarmerService.Services
{
    public class FarmerAuthService : IFarmerAuthService
    {
        private readonly FarmerDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Farmer> _passwordHasher = new();

        public FarmerAuthService(
            FarmerDbContext context,
            IMemoryCache cache,
            IConfiguration configuration)
        {
            _context = context;
            _cache = cache;
            _configuration = configuration;
        }

        private class OtpCacheItem
        {
            public int FarmerId { get; set; }
            public string Otp { get; set; } = string.Empty;
            public int FailedAttempts { get; set; }
        }

        private static string NormalizeMobile(string contact)
        {
            string digits = new string(contact.Where(char.IsDigit).ToArray());
            if (digits.StartsWith("94") && digits.Length == 11)
            {
                return "0" + digits.Substring(2);
            }
            if (digits.Length == 9 && digits.StartsWith("7"))
            {
                return "0" + digits;
            }
            return digits;
        }

        private static (string FirstName, string? LastName) SplitName(string fullName)
        {
            var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return ("Farmer", null);
            if (parts.Length == 1) return (parts[0], null);
            return (parts[0], parts[1]);
        }

        private static string GenerateSixDigitOtp()
        {
            int num = RandomNumberGenerator.GetInt32(100000, 1000000);
            return num.ToString("D6");
        }

        private (string Token, DateTime ExpiresAtUtc) GenerateJwtToken(Farmer farmer)
        {
            string issuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException("JWT Issuer is missing.");
            string audience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException("JWT Audience is missing.");
            string jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key is missing.");

            byte[] keyBytes = Convert.FromBase64String(jwtKey);
            var signingKey = new SymmetricSecurityKey(keyBytes);
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            DateTime expiresAt = DateTime.UtcNow.AddHours(8);

            var claims = new[]
            {
                new Claim("sub", farmer.FarmerId.ToString()),
                new Claim("role", "Farmer"),
                new Claim("name", $"{farmer.FirstName} {farmer.LastName}".Trim())
            };

            var tokenDescriptor = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt,
                signingCredentials: credentials);

            string tokenString = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
            return (tokenString, expiresAt);
        }

        public async Task<(bool Success, int StatusCode, object Payload)> RegisterAsync(RegisterFarmerDto dto)
        {
            string normalizedContact = NormalizeMobile(dto.Contact);
            string normalizedEmail = dto.Email.Trim().ToLower();

            var existingFarmers = await _context.Farmers.ToListAsync();

            bool duplicateExists = existingFarmers.Any(f =>
                NormalizeMobile(f.ContactNo) == normalizedContact ||
                (!string.IsNullOrWhiteSpace(f.Email) && f.Email.Trim().ToLower() == normalizedEmail));

            if (duplicateExists)
            {
                return (false, 409, new
                {
                    message = "A farmer account with this mobile number or email already exists.",
                    accountCreated = false
                });
            }

            var (firstName, lastName) = SplitName(dto.Name);

            var farmer = new Farmer
            {
                FirstName = firstName,
                LastName = lastName,
                ContactNo = normalizedContact,
                Email = dto.Email.Trim(),
                District = dto.District.Trim(),
                AddressLine1 = dto.Address.Trim(),
                AccountStatus = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            farmer.Password = _passwordHasher.HashPassword(farmer, dto.Password);

            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();

            return (true, 201, new
            {
                message = "Farmer registration successful. Waiting for administrator approval.",
                farmerId = farmer.FarmerId,
                role = "Farmer",
                status = farmer.AccountStatus,
                accountCreated = true,
                canLogin = false
            });
        }

        public async Task<(bool Success, int StatusCode, object Payload)> LoginAsync(LoginDto dto)
        {
            string normalizedContact = NormalizeMobile(dto.Contact);

            var farmers = await _context.Farmers.ToListAsync();
            var farmer = farmers.FirstOrDefault(f => NormalizeMobile(f.ContactNo) == normalizedContact);

            if (farmer == null)
            {
                return (false, 401, new
                {
                    message = "Invalid mobile number or password.",
                    authenticated = false,
                    otpSent = false
                });
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(farmer, farmer.Password, dto.Password);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return (false, 401, new
                {
                    message = "Invalid mobile number or password.",
                    authenticated = false,
                    otpSent = false
                });
            }

            if (!farmer.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                string reason = farmer.AccountStatus switch
                {
                    "Pending" => "Your account is pending administrator approval.",
                    "Rejected" => "Your registration request was rejected.",
                    "Suspended" => "Your account has been suspended by the administrator.",
                    _ => $"Account status '{farmer.AccountStatus}' cannot log in."
                };

                return (false, 403, new
                {
                    message = reason,
                    status = farmer.AccountStatus,
                    authenticated = false,
                    otpSent = false
                });
            }

            string otp = GenerateSixDigitOtp();
            string cacheKey = $"FARMER_OTP_{normalizedContact}";

            _cache.Set(cacheKey, new OtpCacheItem
            {
                FarmerId = farmer.FarmerId,
                Otp = otp,
                FailedAttempts = 0
            }, TimeSpan.FromMinutes(5));

            return (true, 200, new
            {
                message = "Credentials verified. Use the OTP to complete login.",
                contact = normalizedContact,
                otp = otp,
                expiresInSeconds = 300,
                otpSent = true
            });
        }

        public async Task<(bool Success, int StatusCode, object Payload)> VerifyOtpAsync(VerifyOtpDto dto)
        {
            string normalizedContact = NormalizeMobile(dto.Contact);
            string cacheKey = $"FARMER_OTP_{normalizedContact}";

            if (!_cache.TryGetValue(cacheKey, out OtpCacheItem? cachedItem) || cachedItem == null)
            {
                return (false, 400, new
                {
                    message = "OTP has expired or was not requested. Please log in again.",
                    verified = false,
                    authenticated = false
                });
            }

            if (cachedItem.Otp != dto.Otp.Trim())
            {
                cachedItem.FailedAttempts++;
                if (cachedItem.FailedAttempts >= 5)
                {
                    _cache.Remove(cacheKey);
                    return (false, 429, new
                    {
                        message = "Too many invalid OTP attempts. Please request a new OTP.",
                        verified = false,
                        authenticated = false
                    });
                }

                return (false, 400, new
                {
                    message = "Invalid OTP code.",
                    verified = false,
                    authenticated = false
                });
            }

            _cache.Remove(cacheKey);

            var farmer = await _context.Farmers.FirstOrDefaultAsync(f => f.FarmerId == cachedItem.FarmerId);
            if (farmer == null || !farmer.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 403, new
                {
                    message = "Farmer account is not active.",
                    verified = false,
                    authenticated = false
                });
            }

            var (accessToken, expiresAtUtc) = GenerateJwtToken(farmer);

            return (true, 200, new
            {
                message = "Login successful.",
                verified = true,
                authenticated = true,
                accessToken = accessToken,
                tokenType = "Bearer",
                expiresAtUtc = expiresAtUtc,
                userId = farmer.FarmerId.ToString(),
                name = $"{farmer.FirstName} {farmer.LastName}".Trim(),
                role = "Farmer"
            });
        }
    }
}