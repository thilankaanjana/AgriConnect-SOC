using AdminService.DTOs;
using AdminService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAdminAuthService _authService;

        public AuthController(IAdminAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            return StatusCode(result.StatusCode, result.Payload);
        }

        // POST: api/auth/verify-otp
        [HttpPost("verify-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var result = await _authService.VerifyOtpAsync(dto);
            return StatusCode(result.StatusCode, result.Payload);
        }

        // POST: api/auth/resend-otp
        [HttpPost("resend-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendOtp([FromBody] ResendOtpDto dto)
        {
            if (!dto.ChallengeId.HasValue || dto.ChallengeId.Value == Guid.Empty)
            {
                return BadRequest(new { message = "Invalid Challenge ID." });
            }

            var result = await _authService.ResendOtpAsync(dto.ChallengeId.Value);
            return StatusCode(result.StatusCode, result.Payload);
        }

        // GET: api/auth/me
        [HttpGet("me")]
        [Authorize(Roles = "Farmer,Supplier,Officer,Admin")]
        public IActionResult GetMyIdentity()
        {
            var userId = User.FindFirst("sub")?.Value;
            var role = User.FindFirst("role")?.Value;

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(role))
            {
                return Unauthorized(new { message = "Required identity claims are missing." });
            }

            return Ok(new
            {
                userId,
                role,
                authenticated = true
            });
        }
    }
}