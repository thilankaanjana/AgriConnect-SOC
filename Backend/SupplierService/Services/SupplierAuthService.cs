using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.Models;

namespace SupplierService.Services
{
    public class SupplierAuthService : ISupplierAuthService
    {
        private readonly SupplierDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Supplier> _passwordHasher = new();

        public SupplierAuthService(
            SupplierDbContext context,
            IMemoryCache cache,
            IConfiguration configuration)
        {
            _context = context;
            _cache = cache;
            _configuration = configuration;
        }

        private class OtpCacheItem
        {
            public int SupplierId { get; set; }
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

        private static string GenerateSixDigitOtp()
        {
            int num = RandomNumberGenerator.GetInt32(100000, 1000000);
            return num.ToString("D6");
        }

        private (string Token, DateTime ExpiresAtUtc) GenerateJwtToken(Supplier supplier)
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
                new Claim("sub", supplier.SupplierId.ToString()),
                new Claim("role", "Supplier"),
                new Claim("name", supplier.CompanyName)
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

        public async Task<(bool Success, int StatusCode, object Payload)> RegisterAsync(RegisterSupplierDto dto)
        {
            string normalizedContact = NormalizeMobile(dto.Contact);
            string normalizedEmail = dto.Email.Trim().ToLower();

            var existingSuppliers = await _context.Suppliers.ToListAsync();

            bool duplicateExists = existingSuppliers.Any(s =>
                NormalizeMobile(s.ContactNo) == normalizedContact ||
                (!string.IsNullOrWhiteSpace(s.Email) && s.Email.Trim().ToLower() == normalizedEmail));

            if (duplicateExists)
            {
                return (false, 409, new
                {
                    message = "A supplier account with this mobile number or email already exists.",
                    accountCreated = false
                });
            }

            var supplier = new Supplier
            {
                CompanyName = dto.Name.Trim(),
                ContactNo = normalizedContact,
                Email = dto.Email.Trim(),
                District = dto.District.Trim(),
                AddressLine1 = dto.Address.Trim(),
                AccountStatus = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            supplier.Password = _passwordHasher.HashPassword(supplier, dto.Password);

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            return (true, 201, new
            {
                message = "Supplier registration successful. Waiting for administrator approval.",
                supplierId = supplier.SupplierId,
                role = "Supplier",
                status = supplier.AccountStatus,
                accountCreated = true,
                canLogin = false
            });
        }

        public async Task<(bool Success, int StatusCode, object Payload)> LoginAsync(LoginDto dto)
        {
            string normalizedContact = NormalizeMobile(dto.Contact);

            var suppliers = await _context.Suppliers.ToListAsync();
            var supplier = suppliers.FirstOrDefault(s => NormalizeMobile(s.ContactNo) == normalizedContact);

            if (supplier == null)
            {
                return (false, 401, new
                {
                    message = "Invalid mobile number or password.",
                    authenticated = false,
                    otpSent = false,
                    tokenIssued = false
                });
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(supplier, supplier.Password, dto.Password);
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

            if (!supplier.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                string reason = supplier.AccountStatus switch
                {
                    "Pending" => "Your supplier account is pending administrator approval.",
                    "Rejected" => "Your supplier registration request was rejected.",
                    "Suspended" => "Your supplier account has been suspended by the administrator.",
                    _ => $"Account status '{supplier.AccountStatus}' cannot log in."
                };

                return (false, 403, new
                {
                    message = reason,
                    status = supplier.AccountStatus,
                    authenticated = false,
                    otpSent = false,
                    tokenIssued = false
                });
            }

            string otp = GenerateSixDigitOtp();
            string cacheKey = $"SUPPLIER_OTP_{normalizedContact}";

            _cache.Set(cacheKey, new OtpCacheItem
            {
                SupplierId = supplier.SupplierId,
                Otp = otp,
                FailedAttempts = 0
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
            string cacheKey = $"SUPPLIER_OTP_{normalizedContact}";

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

            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == cachedItem.SupplierId);
            if (supplier == null || !supplier.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                return (false, 403, new
                {
                    message = "Supplier account is not active.",
                    verified = false,
                    authenticated = false,
                    tokenIssued = false
                });
            }

            var (accessToken, expiresAtUtc) = GenerateJwtToken(supplier);

            return (true, 200, new
            {
                message = "Login successful.",
                verified = true,
                authenticated = true,
                tokenIssued = true,
                accessToken = accessToken,
                tokenType = "Bearer",
                expiresAtUtc = expiresAtUtc,
                userId = supplier.SupplierId.ToString(),
                name = supplier.CompanyName,
                role = "Supplier"
            });
        }
    }
}