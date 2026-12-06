using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Services
{
    /// <summary>Real delivery through SMTP. Used when Email:Host is configured.</summary>
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public SmtpEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool DeliversRealEmail => true;

        public async Task SendAsync(string to, string subject, string body)
        {
            string host = _configuration["Email:Host"]!;
            int port = int.TryParse(_configuration["Email:Port"], out int p) ? p : 587;
            string? user = _configuration["Email:User"];
            string from = _configuration["Email:From"] ?? user ?? "no-reply@localhost";
            bool useSsl = !string.Equals(
                _configuration["Email:EnableSsl"], "false", StringComparison.OrdinalIgnoreCase);

            using var client = new SmtpClient(host, port) { EnableSsl = useSsl };

            if (!string.IsNullOrWhiteSpace(user))
                client.Credentials = new NetworkCredential(user, _configuration["Email:Password"]);

            using var message = new MailMessage(from, to, subject, body);

            await client.SendMailAsync(message);
        }
    }

    /// <summary>
    /// Fallback when no SMTP server is configured. In Development it writes the message
    /// (with the reset link) to the log; elsewhere it logs a warning WITHOUT the content.
    /// </summary>
    public class LoggingEmailSender : IEmailSender
    {
        private readonly ILogger<LoggingEmailSender> _logger;
        private readonly IHostEnvironment _environment;

        public LoggingEmailSender(
            ILogger<LoggingEmailSender> logger,
            IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public bool DeliversRealEmail => false;

        public Task SendAsync(string to, string subject, string body)
        {
            if (_environment.IsDevelopment())
                _logger.LogInformation("E-mail to {To} | {Subject}\n{Body}", to, subject, body);
            else
                _logger.LogWarning(
                    "E-mail is not configured (Email:Host); the message to {To} was not sent.", to);

            return Task.CompletedTask;
        }
    }
}
