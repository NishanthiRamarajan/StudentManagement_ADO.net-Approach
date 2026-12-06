using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StudentManagement.API.Authentication;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class PasswordResetService : IPasswordResetService
    {
        private readonly IAuthRepository _authRepository;
        private readonly PasswordResetTokenService _tokens;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly IHostEnvironment _environment;
        private readonly ILogger<PasswordResetService> _logger;

        public PasswordResetService(
            IAuthRepository authRepository,
            PasswordResetTokenService tokens,
            IEmailSender emailSender,
            IConfiguration configuration,
            IHostEnvironment environment,
            ILogger<PasswordResetService> logger)
        {
            _authRepository = authRepository;
            _tokens = tokens;
            _emailSender = emailSender;
            _configuration = configuration;
            _environment = environment;
            _logger = logger;
        }

        public async Task<string?> RequestResetAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            LoginUser? user = await _authRepository.GetUserForLoginAsync(email.Trim());

            // Unknown e-mail: do exactly what a known one looks like from outside
            if (user == null)
                return null;

            string token = _tokens.Create(user);

            string baseUrl = (_configuration["Frontend:BaseUrl"] ?? "http://localhost:4200")
                .TrimEnd('/');

            string link = $"{baseUrl}/#!/reset-password?token={Uri.EscapeDataString(token)}";

            string body =
                $"Hello {user.Name},\n\n" +
                "We received a request to reset your Student Management Portal password.\n" +
                $"Open this link within 30 minutes to choose a new password:\n\n{link}\n\n" +
                "If you did not ask for this, you can ignore this message; your password stays the same.";

            try
            {
                await _emailSender.SendAsync(user.Email, "Reset your password", body);
            }
            catch (Exception ex)
            {
                // Never let a mail problem reveal that the account exists
                _logger.LogError(ex, "Could not send the password reset e-mail.");
            }

            bool showLinkForLocalTesting =
                _environment.IsDevelopment() && !_emailSender.DeliversRealEmail;

            return showLinkForLocalTesting ? link : null;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
                return false;

            ResetTokenClaims? claims = _tokens.Validate(token);

            if (claims == null)
                return false;

            LoginUser? user = await _authRepository.GetUserForLoginAsync(claims.Email);

            if (user == null)
                return false;

            // Single use: the stamp is derived from the password hash that existed when the
            // token was issued. After any password change it no longer matches.
            bool stampMatches = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(_tokens.CreateStamp(user.PasswordHash)),
                Encoding.UTF8.GetBytes(claims.Stamp));

            if (!stampMatches)
                return false;

            string newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            return await _authRepository.UpdatePasswordAsync(user.UserId, newHash);
        }
    }
}
