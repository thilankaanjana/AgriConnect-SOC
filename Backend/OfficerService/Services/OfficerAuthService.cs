using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using OfficerService.Data;
using OfficerService.DTOs;
using OfficerService.Models;

namespace OfficerService.Services
{
    public class OfficerAuthService : IOfficerAuthService
    {
        private readonly OfficerDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Officer> _passwordHasher = new();

        public OfficerAuthService(
            OfficerDbContext context,
            IMemoryCache cache,
            IConfiguration configuration)
        {
            _context = context;
            _cache = cache;
            _configuration = configuration;
        }

        private class OtpCacheItem
        {
            public int OfficerId { get; set; }
            public string Otp { get; set; } = string.Empty;
            public int FailedAttempts { get; set; }
            public DateTime LastSentUtc { get; set; }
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

        private static string GenerateSixDigitOtp()
        {
            int num = RandomNumberGenerator.GetInt32(100000, 1000000);
            return num.ToString("D6");
        }

        private (string Token, DateTime ExpiresAtUtc) GenerateJwtToken(Officer officer)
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
                new Claim("sub", officer.OfficerId.ToString()),
                new Claim("role", "Officer"),
                new Claim("name", $"{officer.FirstName} {officer.LastName}".Trim())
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

        public async Task<(bool Success, int StatusCode, object Payload)> LoginAsync(LoginDto dto)
        {
            string normalizedContact = NormalizeMobile(dto.Contact);

            var officers = await _context.Officers.ToListAsync();
            var officer = officers.FirstOrDefault(o => NormalizeMobile(o.ContactNo) == normalizedContact);

            if (officer == null)
            {
                return (false, 401, new
                {
                    message = "Invalid mobile number or password.",
                    otpSent = false,
                    authenticated = false,
                    tokenIssued = false
                });
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(officer, officer.Password, dto.Password);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return (false, 401, new
                {
                    message = "Invalid mobile number or password.",
                    otpSent = false,
                    authenticated = false,
                    tokenIssued = false
                });
            }

            if (!officer.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                string reason = officer.AccountStatus switch
                {
                    "Pending" => "Your officer account is pending administrator activation.",
                    "Suspended" => "Your officer account has been suspended by the administrator.",
                    _ => $"Account status '{officer.AccountStatus}' cannot log in."
                };

                return (false, 403, new
                {
                    message = reason,
                    status = officer.AccountStatus,
                    otpSent = false,
                    authenticated = false,
                    tokenIssued = false
                });
            }

            string otp = GenerateSixDigitOtp();
            string cacheKey = $"OFFICER_OTP_{normalizedContact}";

            _cache.Set(cacheKey, new OtpCacheItem
            {
                OfficerId = officer.OfficerId,
                Otp = otp,
                FailedAttempts = 0,
                LastSentUtc = DateTime.UtcNow
            }, TimeSpan.FromMinutes(5));

            return (true, 200, new
            {
                message = "Credentials verified. Use the OTP to complete login.",
                contact = normalizedContact,
                otp = otp,
                expiresInSeconds = 300,
                otpSent = true,
                tokenIssued = false
            });
        }

        public async Task<(bool Success, int StatusCode, object Payload)> VerifyOtpAsync(VerifyOtpDto dto)
        {
            string normalizedContact = NormalizeMobile(dto.Contact);
            string cacheKey = $"OFFICER_OTP_{normalizedContact}";

            if (!_cache.TryGetValue(cacheKey, out OtpCacheItem? cachedItem) || cachedItem == null)
            {
                return (false, 400, new
                {
                    message = "OTP has expired or was not requested. Please log in again.",
                    verified = false,
                    authenticated = false,
                    tokenIssued = false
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
                        authenticated = false,
                        tokenIssued = false
                    });
                }

                return (false, 400, new
                {
                    message = "Invalid OTP code.",
                    verified = false,
                    authenticated = false,
                    tokenIssued = false
                });
            }

            _cache.Remove(cacheKey);

            var officer = await _context.Officers.FirstOrDefaultAsync(o => o.OfficerId == cachedItem.OfficerId);
            if (officer == null || !officer.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 403, new
                {
                    message = "Officer account is not active.",
                    verified = false,
                    authenticated = false,
                    tokenIssued = false
                });
            }

            var (accessToken, expiresAtUtc) = GenerateJwtToken(officer);

            return (true, 200, new
            {
                message = "Login successful.",
                verified = true,
                authenticated = true,
                tokenIssued = true,
                accessToken = accessToken,
                tokenType = "Bearer",
                expiresAtUtc = expiresAtUtc,
                userId = officer.OfficerId.ToString(),
                name = $"{officer.FirstName} {officer.LastName}".Trim(),
                role = "Officer"
            });
        }

        public Task<(bool Success, int StatusCode, object Payload)> ResendOtpAsync(string contact)
        {
            string normalizedContact = NormalizeMobile(contact);
            string cacheKey = $"OFFICER_OTP_{normalizedContact}";

            if (!_cache.TryGetValue(cacheKey, out OtpCacheItem? cachedItem) || cachedItem == null)
            {
                return Task.FromResult<(bool, int, object)>((false, 400, new
                {
                    message = "No active login session found. Please log in again.",
                    otpSent = false,
                    success = false
                }));
            }

            if ((DateTime.UtcNow - cachedItem.LastSentUtc).TotalSeconds < 30)
            {
                return Task.FromResult<(bool, int, object)>((false, 429, new
                {
                    message = "Please wait 30 seconds before requesting a new OTP.",
                    otpSent = false,
                    success = false
                }));
            }

            string newOtp = GenerateSixDigitOtp();
            cachedItem.Otp = newOtp;
            cachedItem.FailedAttempts = 0;
            cachedItem.LastSentUtc = DateTime.UtcNow;

            _cache.Set(cacheKey, cachedItem, TimeSpan.FromMinutes(5));

            return Task.FromResult<(bool, int, object)>((true, 200, new
            {
                message = "A new OTP has been generated.",
                contact = normalizedContact,
                otp = newOtp,
                expiresInSeconds = 300,
                otpSent = true,
                success = true
            }));
        }
    }
}