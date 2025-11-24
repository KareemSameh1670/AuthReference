using AuthReference.API.Models;
using AuthReference.BLL.Services;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthReference.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            try
            {
                await _authService.RegisterAsync(request.Email, request.Password,request.FirstName,request.LastName);
                return Ok(new { message = "User registered successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }

        }
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var authResponse = await _authService.LoginAsync(request.Email, request.Password);
            if (authResponse == null)
                return Unauthorized( "Invalid email or password." );
           return Ok(authResponse);
        }
        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var userId))
            {
                return Unauthorized();
            }
            var userProfile = await _authService.GetUserProfileAsync(userId);
            if (userProfile == null)
                return NotFound();
            return Ok(userProfile);

        }
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(RefreshRequestDto request)
        {
            var authResponse = await _authService.RefreshTokenAsync(request.RefreshToken);
            if(authResponse == null)
                return Unauthorized("Invalid refresh token.");
            return Ok(authResponse);
        }
        [HttpPost("forget-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto request)
        {
            await _authService.ForgetPasswordAsync(request.Email);
            return Ok(new { message = "If this email exists, a password reset token has been sent." });
        }
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
        {
            var result = await _authService.ResetPasswordAsync(request.Token, request.NewPassword);
            if (!result)
            {
                return BadRequest(new {message = "Invalid or expired token." });
            }
            return Ok(new { message = "Password has been reset successfully." });
        }
    }
}
