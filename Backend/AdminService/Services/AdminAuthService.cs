using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using AdminService.Data;
using AdminService.DTOs;
using AdminService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;

namespace AdminService.Services
{
    public class AdminAuthService : IAdminAuthService
    {
        private readonly AdminDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Admin> _passwordHasher = new();

        public AdminAuthService(
            AdminDbContext context,
            IMemoryCache cache,
            IConfiguration configuration)
        {
            _context = context;
            _cache = cache;
            _configuration = configuration;
        }

        private class AdminOtpChallenge
        {
            public Guid ChallengeId { get; set; }
            public int AdminId { get; set; }
            public string Contact { get; set; } = string.Empty;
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

        private static string MaskContact(string normalizedContact)
        {
            if (normalizedContact.Length >= 4)
            {
                return "******" + normalizedContact.Substring(normalizedContact.Length - 4);
            }
            return "******";
        }

        private static string GenerateSixDigitOtp()
        {
            int num = RandomNumberGenerator.GetInt32(100000, 1000000);
            return num.ToString("D6");
        }

        private (string Token, DateTime ExpiresAtUtc) GenerateJwtToken(Admin admin)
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
                new Claim("sub", admin.AdminId.ToString()),
                new Claim("role", "Admin"),
                new Claim("name", $"{admin.FirstName} {admin.LastName}".Trim())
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

            var admins = await _context.Admins.ToListAsync();
            var admin = admins.FirstOrDefault(a => NormalizeMobile(a.ContactNo) == normalizedContact);

            if (admin == null)
            {
                return (false, 401, new
                {
                    message = "Invalid mobile number or password.",
                    authenticated = false,
                    otpSent = false,
                    tokenIssued = false
                });
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(admin, admin.Password, dto.Password);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return (false, 401, new
                {
                    message = "Invalid mobile number or password.",
                    authenticated = false,
                    otpSent = false,
                    tokenIssued = false
                });
            }

            if (!admin.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 403, new
                {
                    message = $"Administrator account is {admin.AccountStatus}.",
                    authenticated = false,
                    otpSent = false,
                    tokenIssued = false
                });
            }

            Guid challengeId = Guid.NewGuid();
            string otp = GenerateSixDigitOtp();
            string cacheKey = $"ADMIN_OTP_{challengeId}";

            _cache.Set(cacheKey, new AdminOtpChallenge
            {
                ChallengeId = challengeId,
                AdminId = admin.AdminId,
                Contact = normalizedContact,
                Otp = otp,
                FailedAttempts = 0,
                LastSentUtc = DateTime.UtcNow
            }, TimeSpan.FromMinutes(5));

            return (true, 200, new
            {
                challengeId = challengeId,
                maskedContact = MaskContact(normalizedContact),
                purpose = "Login",
                otp = otp,
                expiresInSeconds = 300,
                resendAfterSeconds = 30
            });
        }

        public async Task<(bool Success, int StatusCode, object Payload)> VerifyOtpAsync(VerifyOtpDto dto)
        {
            if (!dto.ChallengeId.HasValue || dto.ChallengeId.Value == Guid.Empty)
            {
                return (false, 400, new { message = "Invalid Challenge ID." });
            }

            string cacheKey = $"ADMIN_OTP_{dto.ChallengeId.Value}";

            if (!_cache.TryGetValue(cacheKey, out AdminOtpChallenge? challenge) || challenge == null)
            {
                return (false, 400, new
                {
                    message = "OTP challenge has expired or was not found. Please log in again.",
                    verified = false,
                    accountCreated = false,
                    tokenIssued = false
                });
            }

            if (challenge.Otp != dto.Otp.Trim())
            {
                challenge.FailedAttempts++;
                if (challenge.FailedAttempts >= 5)
                {
                    _cache.Remove(cacheKey);
                    return (false, 429, new
                    {
                        message = "Too many invalid OTP attempts. Please log in again.",
                        verified = false,
                        accountCreated = false,
                        tokenIssued = false
                    });
                }

                return (false, 400, new
                {
                    message = "Invalid OTP code.",
                    verified = false,
                    accountCreated = false,
                    tokenIssued = false
                });
            }

            _cache.Remove(cacheKey);

            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminId == challenge.AdminId);
            if (admin == null || !admin.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 403, new
                {
                    message = "Administrator account is not active.",
                    verified = false,
                    accountCreated = false,
                    tokenIssued = false
                });
            }

            var (accessToken, expiresAtUtc) = GenerateJwtToken(admin);

            return (true, 200, new AuthSuccessResponseDto
            {
                AccessToken = accessToken,
                TokenType = "Bearer",
                ExpiresAtUtc = expiresAtUtc,
                UserId = admin.AdminId.ToString(),
                Name = $"{admin.FirstName} {admin.LastName}".Trim(),
                Role = "Admin",
                AccountCreated = false
            });
        }

        public Task<(bool Success, int StatusCode, object Payload)> ResendOtpAsync(Guid challengeId)
        {
            string cacheKey = $"ADMIN_OTP_{challengeId}";

            if (!_cache.TryGetValue(cacheKey, out AdminOtpChallenge? challenge) || challenge == null)
            {
                return Task.FromResult<(bool, int, object)>((false, 400, new
                {
                    message = "OTP challenge expired or not found. Please log in again.",
                    otpSent = false,
                    success = false
                }));
            }

            if ((DateTime.UtcNow - challenge.LastSentUtc).TotalSeconds < 30)
            {
                return Task.FromResult<(bool, int, object)>((false, 429, new
                {
                    message = "Please wait 30 seconds before requesting a new OTP.",
                    otpSent = false,
                    success = false
                }));
            }

            string newOtp = GenerateSixDigitOtp();
            challenge.Otp = newOtp;
            challenge.FailedAttempts = 0;
            challenge.LastSentUtc = DateTime.UtcNow;

            _cache.Set(cacheKey, challenge, TimeSpan.FromMinutes(5));

            return Task.FromResult<(bool, int, object)>((true, 200, new
            {
                challengeId = challenge.ChallengeId,
                maskedContact = MaskContact(challenge.Contact),
                purpose = "Login",
                otp = newOtp,
                expiresInSeconds = 300,
                resendAfterSeconds = 30,
                otpSent = true,
                success = true
            }));
        }

        public async Task<(bool Success, int StatusCode, object Payload)> ChangePasswordAsync(int adminId, ChangePasswordDto dto)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminId == adminId);
            if (admin == null || !admin.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 404, new { message = "Active administrator account not found." });
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(admin, admin.Password, dto.CurrentPassword);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return (false, 400, new { message = "Current password is incorrect." });
            }

            admin.Password = _passwordHasher.HashPassword(admin, dto.NewPassword);
            await _context.SaveChangesAsync();

            return (true, 200, new
            {
                message = "Password changed successfully.",
                passwordChanged = true,
                savedToDatabase = true
            });
        }
    }
}