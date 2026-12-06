using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.API.Models;

namespace StudentManagement.API.Authentication
{
    public record ResetTokenClaims(string Email, string Stamp);

    /// <summary>
    /// Stateless, single-use password reset tokens (no extra database table).
    ///
    /// * signed with the server key, 30 minutes validity
    /// * a different issuer/audience than login tokens, so one can never be used as the other
    /// * carries a "stamp" derived from the user's CURRENT password hash: as soon as the
    ///   password changes, the stamp no longer matches and the token is dead (single use)
    /// </summary>
    public class PasswordResetTokenService
    {
        private const string Issuer = "StudentManagement.PasswordReset";
        private const string PurposeValue = "password-reset";

        public static readonly TimeSpan DefaultLifetime = TimeSpan.FromMinutes(30);

        private readonly IConfiguration _configuration;

        public PasswordResetTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Create(LoginUser user, TimeSpan? lifetime = null)
        {
            DateTime now = DateTime.UtcNow;
            DateTime expires = now.Add(lifetime ?? DefaultLifetime);
            DateTime notBefore = (expires < now ? expires : now).AddMinutes(-1);

            var credentials = new SigningCredentials(
                SigningKey(),
                SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("purpose", PurposeValue),
                new Claim("reset_email", user.Email),
                new Claim("stamp", CreateStamp(user.PasswordHash))
            };

            var token = new JwtSecurityToken(
                Issuer, Issuer, claims, notBefore, expires, credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public ResetTokenClaims? Validate(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var parameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = SigningKey(),
                ValidateIssuer = true,
                ValidIssuer = Issuer,
                ValidateAudience = true,
                ValidAudience = Issuer,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            try
            {
                var principal = new JwtSecurityTokenHandler()
                    .ValidateToken(token, parameters, out _);

                if (principal.FindFirst("purpose")?.Value != PurposeValue)
                    return null;

                string? email = principal.FindFirst("reset_email")?.Value;
                string? stamp = principal.FindFirst("stamp")?.Value;

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(stamp))
                    return null;

                return new ResetTokenClaims(email, stamp);
            }
            catch (Exception)
            {
                // wrong signature, expired, malformed, wrong issuer ... all mean "not valid"
                return null;
            }
        }

        public string CreateStamp(string passwordHash)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(passwordHash));

            return Convert.ToHexString(hash).Substring(0, 16);
        }

        private SymmetricSecurityKey SigningKey()
            => new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
    }
}
