
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Authentication;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly TokenService _tokenService;
        private readonly IPasswordResetService _passwordResetService;

        public AuthController(
            IAuthService authService,
            TokenService tokenService,
            IPasswordResetService passwordResetService)
        {
            _authService = authService;
            _tokenService = tokenService;
            _passwordResetService = passwordResetService;
        }

        // POST: api/Auth/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var user = await _authService.AuthenticateAsync(login);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password"
                });
            }

            var token = _tokenService.GenerateToken(
                user.UserId,
                user.Name,
                user.Email,
                user.Role,
                user.MustChangePassword
            );

            return Ok(new
            {
                message = user.MustChangePassword
                    ? "Login successful. Password change required."
                    : "Login successful",

                token = token,

                mustChangePassword = user.MustChangePassword,

                user = new
                {
                    user.UserId,
                    user.Name,
                    user.Email,
                    user.Role
                }
            });
        }

        // POST: api/Auth/forgot-password
        // Always answers the same message, so nobody can discover which e-mails have accounts.
        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto request)
        {
            string? developmentLink =
                await _passwordResetService.RequestResetAsync(request.Email);

            return Ok(new
            {
                message = "If an account exists for that email, a password reset link has been sent.",
                developmentLink
            });
        }

        // POST: api/Auth/reset-password
        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto request)
        {
            bool success = await _passwordResetService.ResetPasswordAsync(
                request.Token,
                request.NewPassword);

            if (!success)
            {
                return BadRequest(new
                {
                    message = "This reset link is invalid or has expired. Please request a new one."
                });
            }

            return Ok(new
            {
                message = "Password reset successfully. Please log in with your new password."
            });
        }

        // POST: api/Auth/register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto register)
        {
            try
            {
                var result = await _authService.RegisterAsync(register);

                return StatusCode(201, new
                {
                    message = "Registration successful. Please log in.",
                    id = result.Id,
                    role = result.Role
                });
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Email or number already registered."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Auth/change-password
        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordDto changePassword)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized(new
                {
                    message = "Invalid authentication token"
                });
            }

            bool result = await _authService.ChangePasswordAsync(
                email,
                changePassword
            );

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Current password is incorrect or new password is invalid"
                });
            }

            return Ok(new
            {
                message = "Password changed successfully. Please log in again."
            });
        }
    }
}
